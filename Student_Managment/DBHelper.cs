using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using static Student_Managment.StudentC;
namespace Student_Managment
{
    public class DBHelper
    {

        public static string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\MIDs\Documents\Students.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(cs);
        }
        public static StudentC RetrieveStudentByID(int id)
        {


            string query = "SELECT * FROM Student WHERE FileNb =  @id";

            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read()) // if a record is found
                    {
                        StudentC student = new StudentC
                        {
                            FileNb = (int)reader["FileNb"],
                            Fname = reader["Fname"].ToString(),
                            Lname = reader["Lname"].ToString(),
                            DateOfBirth = Convert.ToDateTime(reader["dateOfBirth"]),
                            Phone = (int)reader["phone"],
                            Picture = reader["picture"] != DBNull.Value ? reader["picture"].ToString() : "pictures/user.jpg",
                            Email = reader["email"].ToString(),
                            RegistrationDate = Convert.ToDateTime(reader["registrationDate"]),
                            MajorId = (int)reader["majorId"],
                            Password = reader["password"] != DBNull.Value ? reader["password"].ToString() : "default123"
                        };

                        return student;
                    }

                }
            }


            return null;
        }

        public static int RetrieveUserIDFromEmailAndPass(string type, string email, string password)//only called when user exists
        {
            string key = (type == "Student") ? "FileNb" : "ID";

            string query = "SELECT " + key + " FROM " + type + " WHERE email = @Email AND password = @Password";

            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    con.Open();
                    int id = (int)cmd.ExecuteScalar();
                    return id;

                }
            }
        }

        public static int UserExists(string type, string email, string password)//1 if a unique entry exists, else -1
        {



            using (SqlConnection con = new SqlConnection(cs))
            {


                string query = "SELECT COUNT(*) FROM " + type + " WHERE email = @Email AND password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);

                    con.Open();
                    int userCount = (int)cmd.ExecuteScalar();

                    if (userCount != 1)
                    {
                        return -1;
                    }
                    else
                        return 1;//only 1 match for this email and password

                }
            }
        }








        public static string RetrieveMajorFromId(int id)//only called when user exists
        {


            string query = "SELECT Name FROM Major WHERE ID = @id";

            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    return (string)cmd.ExecuteScalar();


                }
            }
        }


        public static int NBofRegisteredCoursesOFS(int id)//only called when user exists
        {


            string query = "SELECT COUNT(*) FROM StudentCourse WHERE StudentId = @id and accepted=1";

            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    return (int)cmd.ExecuteScalar();


                }
            }
        }


        public static int NBofPendingCoursesOFS(int id)//only called when user exists
        {


            string query = "SELECT COUNT(*) FROM StudentCourse WHERE StudentId = @id and accepted=0";

            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    return (int)cmd.ExecuteScalar();


                }
            }
        }



        public static double StudentsAverage(int id)//only called when user exists
        {


            string query = "SELECT AVG(grade) FROM Grade WHERE StudentId = @id";

            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();

                    decimal avgDecimal = (decimal)cmd.ExecuteScalar();
                    return Convert.ToDouble(avgDecimal);


                }
            }
        }


        public static List<StudentCourseGrade> GetStudentCourseGrades(int studentId, int year)
        {
            List<StudentCourseGrade> results = new List<StudentCourseGrade>();
            string query = @"
                SELECT 
                    c.code AS CourseCode,
                    sc.date AS RegistrationDate,
                    g.date AS GradeDate,
                    g.grade AS Grade,
                    c.semester AS Semester
                FROM Grade g, StudentCourse sc, Course c
                WHERE g.StudentId = @studentId AND sc.accepted = 1 AND g.CourseId = c.code AND g.StudentId = sc.StudentId AND g.CourseId = sc.CourseId and c.Programyear = @year";

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@studentId", studentId);
                cmd.Parameters.AddWithValue("@year", year);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                       

                            string courseCode = reader["CourseCode"].ToString();
                            DateTime registrationDate = Convert.ToDateTime(reader["RegistrationDate"]);
                            DateTime gradeDate = Convert.ToDateTime(reader["GradeDate"]);
                            double grade = Convert.ToDouble((decimal)reader["Grade"]);
                            int semester = (int)reader["Semester"];

                            StudentCourseGrade info = new StudentCourseGrade(studentId, courseCode, registrationDate, gradeDate, grade, semester, year);

                            results.Add(info);
                        }






                   
                }
            }

            return results;
        }

        public static List<Courses> GetStudentCourses(int studentId)
        {
            List<Courses> results = new List<Courses>();
            string query = @"
                SELECT 
                    c.code AS CourseCode,
                    sc.date AS RegistrationDate,
             
                    c.semester AS Semester,
                    c.Programyear As Year,
                 sc.accepted AS accepted
                FROM StudentCourse sc, Course c
                WHERE sc.StudentId = @studentId AND c.code = sc.CourseId";

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@studentId", studentId);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                      
                            string courseCode = reader["CourseCode"].ToString();
                            DateTime registrationDate = Convert.ToDateTime(reader["RegistrationDate"]);
                            int year = (int)reader["Year"];
                            int semester = (int)reader["Semester"];
                            bool accepted = Convert.ToBoolean(reader["accepted"]);
                            int a = accepted ? 1 : 0;
                            Courses info = new Courses(courseCode, registrationDate, a, semester, year);

                            results.Add(info);
                        






                    }
                }
            }

            return results;
        }

        public static void updateStudent(StudentC s)
        {
            string query = @"UPDATE Student SET 
                        Fname = @Fname,
                        Lname = @Lname,
                        dateOfBirth = @DateOfBirth,
                        phone = @Phone,
                        picture = @Picture,
                        email = @Email,
                        registrationDate = @RegistrationDate,
                        majorId = @MajorId,
                        password = @Password
                    WHERE FileNb = @FileNb";


            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@Fname", s.Fname);
                    cmd.Parameters.AddWithValue("@Lname", s.Lname);
                    cmd.Parameters.AddWithValue("@DateOfBirth", s.DateOfBirth);
                    cmd.Parameters.AddWithValue("@Phone", s.Phone);
                    cmd.Parameters.AddWithValue("@Picture", s.Picture ?? "pictures/user.jpg");
                    cmd.Parameters.AddWithValue("@Email", s.Email);
                    cmd.Parameters.AddWithValue("@RegistrationDate", s.RegistrationDate);
                    cmd.Parameters.AddWithValue("@MajorId", s.MajorId);
                    cmd.Parameters.AddWithValue("@Password", s.Password ?? "default123");
                    cmd.Parameters.AddWithValue("@FileNb", s.FileNb);

                    con.Open();
                    cmd.ExecuteNonQuery();


                }
            }
        }

        public static TeacherC RetrieveteacherById(int id)
        {
            string query = "SELECT * FROM Teacher WHERE ID =  @id";

            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read()) 
                    {
                        TeacherC teacher = new TeacherC
                        {
                            ID = (int)reader["ID"],
                            Fname = reader["Fname"].ToString(),
                            Lname = reader["Lname"].ToString(),
                            DateOfBirth = Convert.ToDateTime(reader["dateOfBirth"]),
                            Phone = (int)reader["phone"],
                            Picture = reader["picture"] != DBNull.Value ? reader["picture"].ToString() : "pictures/user.jpg",
                            Email = reader["email"].ToString(),
                            RegistrationDate = Convert.ToDateTime(reader["registrationDate"]),
                            MajorId = (int)reader["majorId"],
                            Password = reader["password"] != DBNull.Value ? reader["password"].ToString() : "default123"
                        };


                        return teacher;
                    }

                }
            }


            return null;
        }



        public static int getNbOfCoursesTaught(int id)
        {
            string query = "SELECT COUNT(*) FROM TeacherCourse WHERE TeacherId = @id";

            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    return (int)cmd.ExecuteScalar();


                }
            }

        }


        public static List<string> getCoursesTaught(int id)
        {
            List<string> courses = new List<string>();
            string query = "SELECT CourseId FROM TeacherCourse WHERE TeacherId = @id";

            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {



                            string courseId = reader["CourseId"].ToString();
                         courses.Add(courseId);
                         
                          
                        }







                    }


                }
            }

            return courses;

        }




        public static List<StudentCourseGrade> getStudCourseOfTeacher(int teacherId,string CourseCode)
        {
            HashSet<int> ids = new HashSet<int>();
            List<StudentCourseGrade> results = new List<StudentCourseGrade>();
            string query = @"
    SELECT 
        sc.StudentId AS StudentId,
        sc.date AS RegistrationDate,
        g.date AS GradeDate,
        g.grade AS Grade
    FROM StudentCourse sc
    INNER JOIN TeacherCourse tc ON sc.CourseId = tc.CourseId
    INNER JOIN Grade g ON g.StudentId = sc.StudentId AND g.CourseId = tc.CourseId
    WHERE tc.TeacherId = @teacherId AND tc.CourseId = @CourseId";


            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@teacherId", teacherId);
                cmd.Parameters.AddWithValue("@CourseId", CourseCode);

                conn.Open();

            

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        
                           

                            int fileNb = int.Parse(reader["StudentId"].ToString());
                            ids.Append(fileNb);
                            DateTime registrationDate = Convert.ToDateTime(reader["RegistrationDate"]);
                            DateTime gradeDate = Convert.ToDateTime(reader["GradeDate"]);
                            double grade = Convert.ToDouble((decimal)reader["Grade"]);
                           
                            StudentCourseGrade info = new StudentCourseGrade(fileNb, CourseCode, registrationDate, gradeDate, grade, 0, 0);

                            results.Add(info);
                        }   






                    
                }




            }




            query = @"
              SELECT 
    sc.StudentId AS StudentId,
    sc.date AS RegistrationDate,
    g.date AS GradeDate,   
    g.grade AS Grade
FROM StudentCourse sc
INNER JOIN TeacherCourse tc ON sc.CourseId = tc.CourseId
INNER JOIN Grade g ON g.StudentId = sc.StudentId AND g.CourseId = tc.CourseId
WHERE tc.TeacherId = @teacherId AND tc.CourseId = @CourseId

 ";


            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@teacherId", teacherId);
                cmd.Parameters.AddWithValue("@CourseId", CourseCode);

                conn.Open();



                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                       

                            int fileNb = int.Parse(reader["StudentId"].ToString());
                            if (!ids.Contains(fileNb))
                            {
                        DateTime registrationDate = Convert.ToDateTime(reader["RegistrationDate"]);
                            DateTime gradeDate = Convert.ToDateTime(reader["GradeDate"]);
                           

                            StudentCourseGrade info = new StudentCourseGrade(fileNb, CourseCode, registrationDate, gradeDate, 0, 0, 0);

                            results.Add(info);
                            }
                           
                        






                    }
                }




            }

            return results;
        }

        public static int findMajorOfstudent(int fileNb)
        {

            string query = "SELECT majorId FROM Student WHERE FileNb = @id";

            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@id", fileNb);
                    con.Open();

                    return (int)cmd.ExecuteScalar();


                }
            }

        }

        public static List<string> findCoursesInMajor(int major,int fileNb)
        {
           string query = @"  SELECT   code
FROM course 
WHERE majorId = @major
Except

Select courseId
from Studentcourse
where StudentId=@id
";
            List<string> courses = new List<string>();

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", fileNb);

                cmd.Parameters.AddWithValue("@major", major);

                conn.Open();



                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        courses.Add(reader["code"].ToString());

                       
                    }
                }




            }

            return courses;
        }

        public static void insertIntoStudentCourse(int fileNb, string code, DateTime dt, int v)
        {

            bool b = v != 0;
            string query = @"Insert into  Studentcourse(StudentId,CourseId,date,accepted) 
values(@sid,@cid,@date,@accepted)";


            using (SqlConnection con = new SqlConnection(cs))
            {

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@sid", fileNb);
                    cmd.Parameters.AddWithValue("@cid", code);
                    cmd.Parameters.AddWithValue("@date", dt);
                    cmd.Parameters.AddWithValue("@accepted", b);
                   
                    con.Open();
                    cmd.ExecuteNonQuery();


                }
            }
        }
    }
    }

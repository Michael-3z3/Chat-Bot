using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data.SqlTypes;
using System.Text;


namespace ChatBot
{
    internal class UserTask
    {
        public string taskTitle;
        public string taskDescription;
        public DateTime? taskReminder = null;
        public string taskCheckbox = "Not Done";

        // Returns a fresh list of tasks read from the database on each call.
        public List<Task> getTaskDetails()
        {
            var tasks = new List<Task>();
            using (SqlConnection connection = new SqlConnection("Data Source=localhost\\SQLEXPRESS01;Initial Catalog=TaskDB; User ID=ThirdParty; Password=Password123.; TrustServerCertificate = True"))
            {
                connection.Open();
                string query = "SELECT * FROM Tasks";
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Task task = new Task()
                        {
                            TaskID = Convert.ToInt32(reader["TaskID"]),
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString(),
                            Reminder = reader["Reminder"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["Reminder"]),
                            Checkbox = reader["Checkbox"].ToString()
                        };
                        tasks.Add(task);
                    }
                }
            }
            return tasks;
        }

        public void addTask()
        {
            using (SqlConnection connection = new SqlConnection("Data Source=localhost\\SQLEXPRESS01;Initial Catalog=TaskDB; User ID=ThirdParty; Password=Password123.; TrustServerCertificate = True"))
            {
                connection.Open();
                string query = "INSERT INTO Tasks (Title, Description, Reminder, Checkbox) VALUES (@Title, @Description, @Reminder, @Checkbox)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Title", taskTitle);
                command.Parameters.AddWithValue("@Description", taskDescription);


                if (taskReminder.HasValue)
                {
                    command.Parameters.AddWithValue("@Reminder", taskReminder.Value);
                }
                else
                {
                    command.Parameters.AddWithValue("@Reminder", DBNull.Value);
                }
                command.Parameters.AddWithValue("@Checkbox", "Not Done");
                command.ExecuteNonQuery();
            }
        }

        public bool deleteTask(int taskid)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection("Data Source=localhost\\SQLEXPRESS01;Initial Catalog=TaskDB; User ID=ThirdParty; Password=Password123.; TrustServerCertificate = True"))
                {
                    connection.Open();

                    string query = "DELETE FROM Tasks WHERE TaskID = @TaskID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TaskID", taskid); // Uses TaskID as the unique identifier for deletion.
                    command.ExecuteNonQuery();
                    return true; // Returns true if the task was successfully deleted.
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while deleting the task: " + ex.Message);
                return false; // Returns false if an error occurred during deletion.
            }
        }

        public string listToString(List<Task> tasks)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var task in tasks)
            {
                sb.AppendLine($"Task ID: {task.TaskID}");
                sb.AppendLine($"Title: {task.Title}");
                sb.AppendLine($"Description: {task.Description}");

                if (task.Reminder.HasValue)
                {
                    DateTime rem = task.Reminder.Value;
                    sb.AppendLine($"Reminder: {rem.ToString("yyyy/MM/dd HH:mm")}");

                    TimeSpan diff = rem - DateTime.Now;
                    if (diff.TotalSeconds > 0)
                    {
                        string human;
                        if (diff.TotalDays >= 1)
                        {
                            int days = (int)diff.TotalDays;
                            int hours = diff.Hours;
                            human = days == 1 ? $"{days} day" : $"{days} days";
                            if (hours > 0) human += hours == 1 ? $" and {hours} hour" : $" and {hours} hours";
                        }
                        else if (diff.TotalHours >= 1)
                        {
                            int hours = (int)diff.TotalHours;
                            int mins = diff.Minutes;
                            human = hours == 1 ? $"{hours} hour" : $"{hours} hours";
                            if (mins > 0) human += mins == 1 ? $" and {mins} minute" : $" and {mins} minutes";
                        }
                        else
                        {
                            int mins = Math.Max(0, diff.Minutes);
                            int secs = Math.Max(0, diff.Seconds);
                            human = mins == 1 ? $"{mins} minute" : $"{mins} minutes";
                            if (secs > 0) human += secs == 1 ? $" and {secs} second" : $" and {secs} seconds";
                        }

                        sb.AppendLine($"I will remind you in {human}.");
                    }
                    else
                    {
                        sb.AppendLine("Reminder time has already passed.");
                    }
                }
                else
                {
                    sb.AppendLine("Reminder: No reminder set");
                }

                sb.AppendLine($"Checkbox: {task.Checkbox}");
                sb.AppendLine(); // Add an empty line between tasks for better readability
            }
            return " These are all of your tasks:" + "\n" + sb.ToString();
        }

        public string taskRequest()
        {
            return "Would you like to add a task that i can remind you about?";
        }
        public string taskDecline()
        {
            return "No worries, I will not remind you about any tasks.";
        }
        public string userTaskTitle()
        {
            return "Please provide the Title of the task you would like to add in less than 30 letters.";
        }
        public void setUserTaskTitle(string title)
        {
            this.taskTitle = title;
        }
        public string userTaskDescription()
        {
            return "Task Title Saved. Please provide the Description of the task you would like to add";
        }
        public void setUserTaskDescription(string description)
        {
            this.taskDescription = description;
        }

        //This method returns a prompt asking the user if they want to set a reminder for the task.
        public string userReminderPrompt()
        {
            return "Task Description Saved. Do you want a Reminder?";
        }
        
        public string userReminderDecline()
        {
            return "No problem, I will not set a reminder for this task.";
        }
        public string userTaskReminder()
        {
            return "Please provide the date and time for the reminder in the format 'YYYY/MM/DD HH:mm'.";
        }

        public void setUserTaskReminder(DateTime? reminder)
        {
            this.taskReminder = reminder;
        }

        public string taskSaved()
        {
            return "Task saved successfully!";
        }
    }
}

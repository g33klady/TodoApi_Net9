using Microsoft.AspNetCore.Http;
using System;
using TodoApi.Models;

namespace TodoApi
{
    public static class Utils
    {
        public static bool IsItemNameValid(TodoItem item)
        {
            var name = item.Name;
            if (name == null || name.Length > 255 || name.Length < 1)
            {
                return false;
            }
            return true;
        }

        public static bool IsItemDateValid(TodoItem item)
        {
            var date = item.DateDue;
            if (date == DateTime.MinValue)
            {
                return true;
            }
            DateTime today = DateTime.Today;
            var diff = DateTime.Compare(date, today);
            if (diff < 0)
            {
                return false; //item.datedue is in the past
            }
            else
            {
                return true; //item.datedue is today or in the future
            }
        }

        public static void InsertBaseTodoItems(TodoContext context)
        {
            //some base items to have in our todo list on launch so it's not empty
            context.TodoItems.Add(new TodoItem { Name = "See if Marnie is at her shop", DateDue = new DateTime(2026, 05, 15) });
            context.TodoItems.Add(new TodoItem { Name = "Find Lewis' purple shorts", DateDue = new DateTime(2026, 05, 15) });
            context.TodoItems.Add(new TodoItem { Name = "Give Void Mayo to Krobus", DateDue = new DateTime(2026, 05, 20) });
            context.SaveChanges();
        }

        public static bool CanAccess(IHeaderDictionary headers)
        {
            if(headers.ContainsKey("CanAccess"))
            {
                return true;
            }
            return false;
        }
    }
}

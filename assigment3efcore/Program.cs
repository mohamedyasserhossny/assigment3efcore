using assigment3efcore.models;
using System.Threading.Tasks;

namespace assigment3efcore
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
           using var context = new appdbcontext();
            instractor instractor = new instractor()
            {
                FullName = "Ahmed Mohamed",
                Email = "ahmed@gmail.com",
                Bio = "Programming Instructor",
                JoinedDate = DateTime.Now
            };
            context.instractors.Add(instractor);
            await context.SaveChangesAsync();

        }
    }
}

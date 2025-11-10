using FluentAssertions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests.Repositories
{
    public class InterviewsRepositoryTests
    {
        private readonly IInterviewsRepository _sut;
        private readonly AppDbContext _context;
        public InterviewsRepositoryTests()
        {
            _context = GetDbContext();
            _sut = new InterviewsRepository(_context);
        }

        [Fact]
        public async Task InterviewsRepository_GetById_ReturnPassedInterview()
        {
            var passedInterview = new PassedInterview
            {
                NameOfProfession = "Software Engineer",
                Industry = "Information Technology",
                CountOfScore = 10,
                CountOfSuccessScore = 8,
                Level = "Middle",
                Questions = new List<Question>
                {
                    new Question
                    {
                        AIQuestion = "What is polymorphism in OOP?",
                        Answer = "It is the ability of objects to take on many forms.",
                        Feedback = "Correct answer. Well explained.",
                        IsCorrect = true
                    },
                    new Question
                    {
                        AIQuestion = "What is a REST API?",
                        Answer = "It's a type of API used in web services.",
                        Feedback = "Partially correct. Needs more detail.",
                        IsCorrect = false
                    }
                }
            };

            await _context.PassedInterviews.AddAsync(passedInterview);
            await _context.SaveChangesAsync();

            var result = await _sut.GetById(passedInterview.Id);

            result.NameOfProfession.Should().Be("Software Engineer");
            result.Industry.Should().Be("Information Technology");
        }

        [Fact]
        public async Task InterviewsRepository_GetById_ThrowKeyNotFound()
        {
            var id = Guid.NewGuid();

            Func<Task> act = async () => await _sut.GetById(id);

            await act.Should().ThrowAsync<KeyNotFoundException>();
        }

        [Fact]
        public async Task InterviewsRepository_Add_AddsInterviewToDb()
        {
            var passedInterview = new PassedInterview
            {
                NameOfProfession = "Software Engineer",
                Industry = "Information Technology",
                CountOfScore = 10,
                CountOfSuccessScore = 8,
                Level = "Middle",
                Questions = new List<Question>
                {
                    new Question
                    {
                        AIQuestion = "What is polymorphism in OOP?",
                        Answer = "It is the ability of objects to take on many forms.",
                        Feedback = "Correct answer. Well explained.",
                        IsCorrect = true
                    },
                    new Question
                    {
                        AIQuestion = "What is a REST API?",
                        Answer = "It's a type of API used in web services.",
                        Feedback = "Partially correct. Needs more detail.",
                        IsCorrect = false
                    }
                }
            };

            await _sut.Add(passedInterview);

            var interviews = await _context.PassedInterviews.ToListAsync();

            interviews.Should().HaveCount(1);
            interviews[0].NameOfProfession.Should().Be("Software Engineer");
        }

        [Fact]
        public async Task InterviewsRepository_Update()
        {
            var passedInterview = new PassedInterview
            {
                NameOfProfession = "Software Engineer",
                Industry = "Information Technology",
                CountOfScore = 10,
                CountOfSuccessScore = 8,
                Level = "Middle",
                Questions = new List<Question>
                {
                    new Question
                    {
                        AIQuestion = "What is polymorphism in OOP?",
                        Answer = "It is the ability of objects to take on many forms.",
                        Feedback = "Correct answer. Well explained.",
                        IsCorrect = true
                    },
                    new Question
                    {
                        AIQuestion = "What is a REST API?",
                        Answer = "It's a type of API used in web services.",
                        Feedback = "Partially correct. Needs more detail.",
                        IsCorrect = false
                    }
                }
            };
            await _context.PassedInterviews.AddAsync(passedInterview);
            await _context.SaveChangesAsync();

            passedInterview.NameOfProfession = "DevOps";

            await _sut.Update(passedInterview);

            var interview = await _context.PassedInterviews.FindAsync(passedInterview.Id);

            interview.Should().NotBeNull();
            interview.NameOfProfession.Should().Be("DevOps");
            interview.Industry.Should().Be(passedInterview.Industry);
        }

        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new AppDbContext(options);
            return context;
        }
    }
}

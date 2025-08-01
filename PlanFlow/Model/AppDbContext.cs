
using PlanFlow.Model;
using System.Data.Entity;

public class AppDbContext : DbContext
{
    public DbSet<Detail> Details { get; set; }
    public DbSet<Worker> Workers { get; set; }
    public DbSet<Operation> Operations { get; set; }
    public DbSet<OperationStatus> OperationStatuses { get; set; }
    public DbSet<WorkPlan> WorkPlans { get; set; }
    public DbSet<DetailOperation> DetailOperations { get; set; }
    public AppDbContext() : base("name=dbWorkForEmployeeEntities") { }
}
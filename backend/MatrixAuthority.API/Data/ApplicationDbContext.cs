using Microsoft.EntityFrameworkCore;
using MatrixAuthority.API.Models;

namespace MatrixAuthority.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<ApprovalTemplate> ApprovalTemplates { get; set; }
        public DbSet<ApprovalTemplateStep> ApprovalTemplateSteps { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<ApprovalRequest> ApprovalRequests { get; set; }
        public DbSet<ApprovalStepInstance> ApprovalStepInstances { get; set; }
        public DbSet<WebhookLog> WebhookLogs { get; set; }
        public DbSet<UserApplicationPermission> UserApplicationPermissions { get; set; }

        // BPM Entities
        public DbSet<WorkflowRule> WorkflowRules { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<ApprovalGroup> ApprovalGroups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<TransactionType> TransactionTypes { get; set; }

        // Notification Entities
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<EmailLog> EmailLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<User>()
                .HasMany(u => u.RequestedApprovals)
                .WithOne(ar => ar.Requester!)
                .HasForeignKey(ar => ar.RequesterUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ApprovalTemplate>()
                .HasOne(at => at.Creator)
                .WithMany(u => u.CreatedApprovalTemplates)
                .HasForeignKey(at => at.CreatedById)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ApprovalTemplate>()
                .HasMany(at => at.Steps)
                .WithOne(ats => ats.Template!)
                .HasForeignKey(ats => ats.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApprovalTemplateStep>()
                .HasOne(ats => ats.AssignedApprover)
                .WithMany()
                .HasForeignKey(ats => ats.ApproverUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ApprovalRequest>()
                .HasOne(ar => ar.Application)
                .WithMany(a => a.ApprovalRequests)
                .HasForeignKey(ar => ar.ApplicationId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ApprovalRequest>()
                .HasOne(ar => ar.Template)
                .WithMany(at => at.Requests)
                .HasForeignKey(ar => ar.TemplateId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ApprovalRequest>()
                .HasMany(ar => ar.Steps)
                .WithOne(asi => asi.Request!)
                .HasForeignKey(asi => asi.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApprovalStepInstance>()
                .HasOne(asi => asi.Approver)
                .WithMany()
                .HasForeignKey(asi => asi.ApprovedById)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ApprovalStepInstance>()
                .HasOne(asi => asi.AssignedApprover)
                .WithMany(u => u.ApprovalSteps)
                .HasForeignKey(asi => asi.ApproverUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Configure JSON columns for MySQL
            modelBuilder.Entity<ApprovalRequest>()
                .Property(e => e.Data)
                .HasColumnType("json");

            modelBuilder.Entity<WorkflowRule>()
                .Property(e => e.Conditions)
                .HasColumnType("json");

            modelBuilder.Entity<WorkflowRule>()
                .Property(e => e.ActionDetails)
                .HasColumnType("json");

            modelBuilder.Entity<WebhookLog>()
                .HasOne(wl => wl.Request)
                .WithMany(ar => ar.WebhookLogs)
                .HasForeignKey(wl => wl.RequestId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<WebhookLog>()
                .HasOne(wl => wl.Application)
                .WithMany(a => a.WebhookLogs)
                .HasForeignKey(wl => wl.ApplicationId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<UserApplicationPermission>()
                .HasOne(uap => uap.User)
                .WithMany(u => u.Permissions)
                .HasForeignKey(uap => uap.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<UserApplicationPermission>()
                .HasOne(uap => uap.Application)
                .WithMany(a => a.UserPermissions)
                .HasForeignKey(uap => uap.ApplicationId)
                .OnDelete(DeleteBehavior.NoAction);

            // BPM Configurations
            // User - Manager (Self-referencing)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Manager)
                .WithMany(u => u.Subordinates)
                .HasForeignKey(u => u.ManagerId)
                .OnDelete(DeleteBehavior.NoAction);

            // WorkflowRule - Application
            modelBuilder.Entity<WorkflowRule>()
                .HasOne(wr => wr.Application)
                .WithMany()
                .HasForeignKey(wr => wr.ApplicationId)
                .OnDelete(DeleteBehavior.NoAction);

            // UserRole relationships
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // GroupMember relationships
            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.User)
                .WithMany(u => u.GroupMemberships)
                .HasForeignKey(gm => gm.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.Group)
                .WithMany(g => g.GroupMembers)
                .HasForeignKey(gm => gm.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // TransactionType relationships
            modelBuilder.Entity<TransactionType>()
                .HasOne(tt => tt.Application)
                .WithMany()
                .HasForeignKey(tt => tt.ApplicationId)
                .OnDelete(DeleteBehavior.NoAction);

            // Notification relationships
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // EmailLog relationships
            modelBuilder.Entity<EmailLog>()
                .HasOne(el => el.RelatedUser)
                .WithMany()
                .HasForeignKey(el => el.RelatedUserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
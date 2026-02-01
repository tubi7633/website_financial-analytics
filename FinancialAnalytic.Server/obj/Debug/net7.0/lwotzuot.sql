IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    [DateOfBirth] datetime2 NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [Balance] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
);
GO

CREATE TABLE [Expenses] (
    [ExpenseId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [ExpenseDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Expenses] PRIMARY KEY ([ExpenseId]),
    CONSTRAINT [FK_Expenses_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Goals] (
    [GoalId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [GoalName] nvarchar(max) NOT NULL,
    [TargetAmount] decimal(18,2) NOT NULL,
    [TargetDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Goals] PRIMARY KEY ([GoalId]),
    CONSTRAINT [FK_Goals_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Incomes] (
    [IncomeId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Source] nvarchar(max) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [ReceivedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Incomes] PRIMARY KEY ([IncomeId]),
    CONSTRAINT [FK_Incomes_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Investments] (
    [InvestmentId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [InvestmentDate] datetime2 NOT NULL,
    [CurrentValue] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Investments] PRIMARY KEY ([InvestmentId]),
    CONSTRAINT [FK_Investments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Loans] (
    [LoanId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [InitialAmount] decimal(18,2) NOT NULL,
    [InterestRate] decimal(18,2) NOT NULL,
    [MonthsTerm] int NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [RemainingAmount] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Loans] PRIMARY KEY ([LoanId]),
    CONSTRAINT [FK_Loans_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Recommendations] (
    [RecommendationId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [RecommendationText] nvarchar(max) NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Recommendations] PRIMARY KEY ([RecommendationId]),
    CONSTRAINT [FK_Recommendations_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Savings] (
    [SavingId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [InterestRate] decimal(18,2) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Savings] PRIMARY KEY ([SavingId]),
    CONSTRAINT [FK_Savings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Expenses_UserId] ON [Expenses] ([UserId]);
GO

CREATE INDEX [IX_Goals_UserId] ON [Goals] ([UserId]);
GO

CREATE INDEX [IX_Incomes_UserId] ON [Incomes] ([UserId]);
GO

CREATE INDEX [IX_Investments_UserId] ON [Investments] ([UserId]);
GO

CREATE INDEX [IX_Loans_UserId] ON [Loans] ([UserId]);
GO

CREATE INDEX [IX_Recommendations_UserId] ON [Recommendations] ([UserId]);
GO

CREATE INDEX [IX_Savings_UserId] ON [Savings] ([UserId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250703061335_initial', N'7.0.4');
GO

COMMIT;
GO


using InternUp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternUp.Infrastructure.Persistence.Migrations;

[DbContext(typeof(InternUpDbContext))]
[Migration("20261207120000_AddUserIsActive")]
partial class AddUserIsActive
{
}

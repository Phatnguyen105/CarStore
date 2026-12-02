global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
global using Microsoft.EntityFrameworkCore.Diagnostics;
global using Microsoft.EntityFrameworkCore.Storage;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

global using CarStore.Infrastructure.Persistence.Configurations.Common;
global using CarStore.Domain.Common;
global using CarStore.Domain.Catalog;
global using CarStore.Domain.Catalog.Enums;
global using CarStore.Domain.Media;
global using CarStore.Domain.Carts;
global using CarStore.Domain.Customers;
global using CarStore.Domain.Orders;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Configuration;

global using CarStore.Application.Abstractions.Persistence;
global using CarStore.Application.Models.Common.Responses;
global using CarStore.Infrastructure.Interceptors;
global using CarStore.Infrastructure.Persistence;
global using CarStore.Infrastructure.Persistence.Repositories;
global using CarStore.Infrastructure.Persistence.UnitOfWork;

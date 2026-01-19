

//Service containern-här sätts alla tjänster upp som skall användas i applikationen

using DemoWebApi_repetition.Core.Interfaces;
using DemoWebApi_repetition.Core.Services;
using DemoWebApi_repetition.Data.Interfaces;
using DemoWebApi_repetition.Data.Repos;

var builder = WebApplication.CreateBuilder(args);

//Här anger vi att det skall vara ett web api med controllers
builder.Services.AddControllers();

//Swagger generatorn kommer att gå igenom alla endpoints och skapa en JSON fil med dokumentation
builder.Services.AddSwaggerGen();

//Vi sätter upp både servicen och repot med DI för att kunna skapa lösa kopplingar och injecta via konstruktorn
builder.Services.AddScoped<IUserService,UserService >();
builder.Services.AddScoped<IUserRepo,UserRepo>();



//Request pipeline- ett långt rör som requesten går igenom innan det kommer till endpointen.
//Det kan vara saker som routing och hantering av inloggningar och behörighet
var app = builder.Build();


//Routing innebär att mappa url:en som anges med rätt endpoint
app.UseRouting();
app.UseEndpoints(endpoints => {  endpoints.MapControllers(); });


//Detta lägger till Swagger och den grafiska presentationen som läser från JSON filen och visar på ett enklare sätt
app.UseSwagger();
app.UseSwaggerUI();


app.Run();

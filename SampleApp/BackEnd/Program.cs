using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    // current workaround for port forwarding in codespaces
    // https://github.com/dotnet/aspnetcore/issues/57332
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Servers = [];
        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
// backend/index.js
const express = require('express');
const mongoose = require('mongoose');
const cors = require('cors');
const stripe = require('stripe')('your_stripe_secret_key');

const app = express();
app.use(cors());
app.use(express.json());

// MongoDB models
const UserSchema = new mongoose.Schema({
  email: String,
    password: String, // For simplicity; in production, hash passwords!
      transactions: [{ amount: Number, method: String, date: Date }]
      });
      const User = mongoose.model('User', UserSchema);

      // Connect MongoDB
      mongoose.connect('mongodb://localhost:27017/unlimited_wallet', {
        useNewUrlParser: true,
          useUnifiedTopology: true
          }).then(() => console.log('MongoDB connected'));

          // User registration (simplified)
          app.post('/api/register', async (req, res) => {
            const { email, password } = req.body;
              const userExists = await User.findOne({ email });
                if (userExists) return res.status(400).json({ error: 'User already exists' });

                  const user = new User({ email, password, transactions: [] });
                    await user.save();
                      res.json({ message: 'User registered' });
                      });

                      // Simulated unlimited balance API
                      app.get('/api/balance/:email', async (req, res) => {
                        const user = await User.findOne({ email: req.params.email });
                          if (!user) return res.status(404).json({ error: 'User not found' });

                            res.json({ balance: Number.MAX_SAFE_INTEGER });
                            });

                            // Create Stripe PaymentIntent for card payment
                            app.post('/api/pay', async (req, res) => {
                              const { amount, email } = req.body;
                                const user = await User.findOne({ email });
                                  if (!user) return res.status(404).json({ error: 'User not found' });

                                    // Create payment intent with Stripe
                                      const paymentIntent = await stripe.paymentIntents.create({
                                          amount: amount * 100, // in cents
                                              currency: 'usd',
                                                  payment_method_types: ['card'],
                                                    });

                                                      // Log transaction with simulated unlimited balance (no deduction)
                                                        user.transactions.push({ amount, method: 'card', date: new Date() });
                                                          await user.save();

                                                            res.json({ clientSecret: paymentIntent.client_secret });
                                                            });

                                                            // Get user transactions
                                                            app.get('/api/transactions/:email', async (req, res) => {
                                                              const user = await User.findOne({ email: req.params.email });
                                                                if (!user) return res.status(404).json({ error: 'User not found' });

                                                                  res.json({ transactions: user.transactions });
                                                                  });

                                                                  const PORT = 5000;
                                                                  app.listen(PORT, () => console.log(`Server running on port ${PORT}`));
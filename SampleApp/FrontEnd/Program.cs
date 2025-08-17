using FrontEnd.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

builder.Services.AddHttpClient<WeatherForecastClient>(c =>
{
    var url = builder.Configuration["WEATHER_URL"] 
        ?? throw new InvalidOperationException("WEATHER_URL is not set");

    c.BaseAddress = new(url);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.Run();
// frontend/src/App.js
import React, { useState } from 'react';

function App() {
  const [email, setEmail] = useState('');
    const [amount, setAmount] = useState('');
      const [balance, setBalance] = useState(null);
        const [transactions, setTransactions] = useState([]);

          const fetchBalance = async () => {
              const res = await fetch(`http://localhost:5000/api/balance/${email}`);
                  const data = await res.json();
                      setBalance(data.balance);
                        };

                          const fetchTransactions = async () => {
                              const res = await fetch(`http://localhost:5000/api/transactions/${email}`);
                                  const data = await res.json();
                                      setTransactions(data.transactions);
                                        };

                                          const pay = async () => {
                                              const res = await fetch('http://localhost:5000/api/pay', {
                                                    method: 'POST',
                                                          headers: { 'Content-Type': 'application/json' },
                                                                body: JSON.stringify({ amount: Number(amount), email }),
                                                                    });
                                                                        const data = await res.json();
                                                                            alert('Payment processed (simulation).');
                                                                                fetchTransactions();
                                                                                  };

                                                                                    return (
                                                                                        <div style={{ padding: 20 }}>
                                                                                              <h1>Unlimited Money Wallet Simulator</h1>
                                                                                                    <input placeholder="Enter your email" value={email} onChange={e => setEmail(e.target.value)} />
                                                                                                          <button onClick={fetchBalance}>Get Balance</button>
                                                                                                                {balance !== null && <p>Balance: {balance.toLocaleString()}</p>}

                                                                                                                      <h2>Make Payment</h2>
                                                                                                                            <input placeholder="Amount" value={amount} onChange={e => setAmount(e.target.value)} type="number" />
                                                                                                                                  <button onClick={pay}>Pay with Card (Simulated)</button>

                                                                                                                                        <h2>Transactions</h2>
                                                                                                                                              <button onClick={fetchTransactions}>Load Transactions</button>
                                                                                                                                                    <ul>
                                                                                                                                                            {transactions.map((t, idx) => (
                                                                                                                                                                      <li key={idx}>{t.amount} via {t.method} on {new Date(t.date).toLocaleString()}</li>
                                                                                                                                                                              ))}
                                                                                                                                                                                    </ul>
                                                                                                                                                                                        </div>
                                                                                                                                                                                          );
                                                                                                                                                                                          }

                                                                                                                                                                                          export default App;
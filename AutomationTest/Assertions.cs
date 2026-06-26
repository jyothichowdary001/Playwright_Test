using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static Microsoft.Playwright.Assertions;

namespace Automation_Test.AutomationTest
{
    public class Assertions
    {
        [Test]
        public async Task Assertmeth()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://testautomationpractice.blogspot.com/");
            //await Expect(page.Locator("//label[contains(.,'Name:')]")).ToBeVisibleAsync();
            //await Expect(page.GetByText("Name:")).ToHaveTextAsync("Name:");
            //await Expect(page.GetByText("Copy Text")).ToBeDisabledAsync();
            //await Expect(page.GetByText("Name:")).ToContainTextAsync("Name:");
            //await Expect(page.Locator("//input[@id='name']")).ToHaveValueAsync("name");
            await Expect(page.Locator("//input[@class='form-control']")).ToHaveClassAsync("form-control");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Playwright;

namespace Automation_Test.AutomationTest
{
    public class AllTextContent
    {
        [Test]
        public async Task Gettingalltextcontent()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page=await context.NewPageAsync();
            await page.GotoAsync("https://testautomationpractice.blogspot.com/");
           // var value = await page.Locator("//label[@for='textbox']").AllTextContentsAsync();
            var value = await page.Locator("//label[@for='textbox']").AllInnerTextsAsync();
            var test = value.Count();
            Console.WriteLine(test);
            foreach(var item in value)
            {
                Console.WriteLine(item);
                if(item.Equals("Email:"))
                    {
                    Console.WriteLine(item);
                    break;
                }
            }

        }
    }
}

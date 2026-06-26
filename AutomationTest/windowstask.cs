using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class windowtask
    {
        [Test]
        public async Task test()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://www.hyrtutorials.com/p/window-handles-practice.html");
            await page.WaitForSelectorAsync("//button[contains(text(),'Open Multiple Windows')]");
            await page.RunAndWaitForPopupAsync(async () =>
            {
                await page.Locator("//button[contains(text(),'Open Multiple Windows')]").ClickAsync();
            });

            await page.WaitForTimeoutAsync(5000);

            var pages = context.Pages;

            var length = pages.Count;
            Console.WriteLine("Total pages;" + length);
            var pages2 = pages;
            foreach (var item in pages2)
            {
                var title = item.Url;
                Console.WriteLine("Title:" + title);
                String title1 = await item.TitleAsync();
                Console.WriteLine("Title:" + title1);
                if (title.Equals("https://www.hyrtutorials.com/p/basic-controls.html"))
                {
                    await item.BringToFrontAsync();
                    await item.Locator("//input[@id ='firstName']").FillAsync("jyothi");
                    await page.WaitForTimeoutAsync(4000);
                    //await page.Locator("//input[@id ='firstName']").FillAsync("ParentWindow");
                    //string data = await page.TitleAsync();
                    //Console.WriteLine("Title :" + data);
                    await item.WaitForTimeoutAsync(4000);
                }
                else
                {
                    Console.WriteLine("Title does not match");
                    await item.WaitForTimeoutAsync(4000);
                }

            }


        }

    }
}
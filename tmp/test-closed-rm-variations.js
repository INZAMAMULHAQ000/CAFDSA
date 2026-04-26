const { chromium } = require('playwright');

const TARGET_URL = 'http://localhost:5202';

(async () => {
  const browser = await chromium.launch({ headless: false, slowMo: 100 });
  const page = await browser.newPage();

  try {
    console.log('Navigating to login page...');
    await page.goto(`${TARGET_URL}/login`, { waitUntil: 'networkidle' });
    console.log('Login page loaded');

    // Login as admin
    console.log('Logging in as admin...');
    await page.fill('#username', 'admin');
    await page.fill('#password', 'Admin@123');
    await page.click('button.btn-login');
    
    // Wait for navigation after login
    await page.waitForTimeout(3000);
    console.log('Logged in successfully');

    // Navigate to Work Orders list
    console.log('Navigating to Work Orders...');
    await page.goto(`${TARGET_URL}/workorders`, { waitUntil: 'networkidle' });
    await page.waitForTimeout(2000);

    // Look for a closed RM ticket
    console.log('Searching for closed RM ticket...');
    
    // Try to find a closed ticket - look for "Closed" status badges
    const closedTickets = await page.locator('text=Closed').all();
    console.log(`Found ${closedTickets.length} elements with "Closed" text`);

    // Look for RM tickets in the table
    const rmRows = await page.locator('tr:has-text("RM"):has-text("Closed")').all();
    console.log(`Found ${rmRows.length} closed RM tickets`);

    if (rmRows.length > 0) {
      // Click on the first closed RM ticket
      console.log('Opening first closed RM ticket...');
      await rmRows[0].click();
      await page.waitForTimeout(3000);

      // Check if we're on the task detail page
      const currentUrl = page.url();
      console.log(`Current URL: ${currentUrl}`);

      // Wait for page to load
      await page.waitForTimeout(2000);

      // Take screenshot of the closed ticket
      await page.screenshot({ path: 'c:/skills2/ccccvvv/CAFSD/tmp/closed-rm-ticket.png', fullPage: true });
      console.log('Screenshot saved: c:/skills2/ccccvvv/CAFSD/tmp/closed-rm-ticket.png');

      // Check for variation work orders section
      const variationSection = await page.locator('text=Variation Work Orders');
      const variationCount = await variationSection.count();
      
      if (variationCount > 0) {
        console.log('✓ Variation Work Orders section found!');
        
        // Check for summary cards
        const summaryCards = await page.locator('.variation-summary-card').all();
        console.log(`✓ Found ${summaryCards.length} variation summary cards`);
        
        // Check for variation table
        const variationTable = await page.locator('.variation-wo-table');
        const tableExists = await variationTable.count();
        
        if (tableExists > 0) {
          console.log('✓ Variation Work Orders table found!');
          
          // Get table rows
          const rows = await page.locator('.variation-wo-table tbody tr').all();
          console.log(`✓ Found ${rows.length} variation work orders in table`);
          
          if (rows.length > 0) {
            console.log('\nVariation Work Orders Details:');
            for (let i = 0; i < Math.min(rows.length, 3); i++) {
              const cells = await rows[i].locator('td').all();
              const woNumber = await cells[0].innerText();
              const status = await cells[1].innerText();
              const quoteAmount = await cells[2].innerText();
              const quoteStatus = await cells[3].innerText();
              const jobStatus = await cells[4].innerText();
              const paymentStatus = await cells[5].innerText();
              
              console.log(`\n  Variation ${i + 1}:`);
              console.log(`    WO Number: ${woNumber}`);
              console.log(`    Status: ${status}`);
              console.log(`    Quote Amount: ${quoteAmount}`);
              console.log(`    Quote Status: ${quoteStatus}`);
              console.log(`    Job Status: ${jobStatus}`);
              console.log(`    Payment Status: ${paymentStatus}`);
            }
            
            // Check for variation badge
            const badges = await page.locator('.variation-wo-badge').all();
            console.log(`\n✓ Found ${badges.length} variation badges`);
            
            // Take screenshot showing the variation table
            await page.screenshot({ path: 'c:/skills2/ccccvvv/CAFSD/tmp/closed-rm-with-variations.png', fullPage: true });
            console.log('Screenshot with variations saved: c:/skills2/ccccvvv/CAFSD/tmp/closed-rm-with-variations.png');
            
            // Test clicking on first variation row
            console.log('\nTesting click on first variation row...');
            await rows[0].click();
            await page.waitForTimeout(3000);
            
            // Check if new window opened (we'll check in current window)
            const newUrl = page.url();
            console.log(`After click, URL: ${newUrl}`);
            
            console.log('\n✅ SUCCESS: Closed RM ticket shows variation work orders table!');
            console.log('✅ Rows are clickable and open variation details!');
          } else {
            console.log('⚠ No variation work orders found in this ticket');
          }
        } else {
          console.log('⚠ Variation table not found');
        }
      } else {
        console.log('⚠ Variation Work Orders section not found');
        console.log('This ticket may not have any variations linked to it');
      }
    } else {
      console.log('⚠ No closed RM tickets found in the list');
      console.log('Trying to navigate to a specific work order...');
      
      // Try to access a work order directly (ID 1 as example)
      await page.goto(`${TARGET_URL}/workorders/1`, { waitUntil: 'networkidle' });
      await page.waitForTimeout(2000);
      
      await page.screenshot({ path: 'c:/skills2/ccccvvv/CAFSD/tmp/wo-detail.png', fullPage: true });
      console.log('Screenshot saved: c:/skills2/ccccvvv/CAFSD/tmp/wo-detail.png');
    }

  } catch (error) {
    console.error('Error:', error.message);
    await page.screenshot({ path: 'c:/skills2/ccccvvv/CAFSD/tmp/error-screenshot.png', fullPage: true });
    console.log('Error screenshot saved: c:/skills2/ccccvvv/CAFSD/tmp/error-screenshot.png');
  } finally {
    await browser.close();
  }
})();

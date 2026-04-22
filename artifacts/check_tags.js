const fs = require('fs');
const content = fs.readFileSync('artifacts/tags.csv', 'utf8');
const lines = content.split('\n').slice(2); // Skip header

let balance = 0;
for (const line of lines) {
    if (!line.trim()) continue;
    const [lineNum, text] = line.split(/,"/);
    const cleanText = text.replace(/"$/, '');
    
    // Count occurrences on this line
    const opens = (cleanText.match(/<div/g) || []).length;
    const closes = (cleanText.match(/<\/div/g) || []).length;
    
    balance += opens;
    balance -= closes;
    
    if (balance < 0) {
        console.log(`Orphan at line ${lineNum.replace(/"/g, '')}: ${cleanText}`);
        break;
    }
}
console.log(`Final balance: ${balance}`);

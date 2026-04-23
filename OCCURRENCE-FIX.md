as of now we have 4 different frequencies 1M 3M 6M and 12M

each frequency has different PPM plans and through excel upload these frequencies based PPM plans are validated and we create work orders...

as of now the status is each Asset for ex: Asset-01 has 4 PPM plans based on Frequencies for 1 Year

1M  ppm - Every Month
3M  ppm - 4 Occurences
6M  ppm - 2 occurences
12M ppm - 1 occurrence



Which means 

M1 - 1M
M2 - 1M
M1 - 1M, 3M
M2 - 1M
M1 - 1M
M2 - 1M, 3M and 6M
M1 - 1M
M2 - 1M
M1 - 1M, 3M
M2 - 1M
M1 - 1M
M2 - 1M, 3M, 6M and 12M 

Where (M - Month)


This is what system is considering right now.. I mean the Code Logic..which doesn't makes sense..

but what exactly needed is should be

M - Month

M1 - 1M
M2 - 1M
M1 - 3M and not 1M
M2 - 1M
M1 - 1M
M2 - 6M and not 1M or 3M
M1 - 1M
M2 - 1M
M1 - 3M and not 1M
M2 - 1M
M1 - 1M
M2 - 12M and not 1M or 3M or 6M


how we are going to fix this issue once and for all?? please help me fix this by analyzing and indexing the right and respective code behind this logic and make it Fix..

so display the logic wherever it is shown..

Also when during exporting the excel then it should also skip the respective dates as well...



because the excel shows the Each frequency then the occurrence should automatically skip the calculative ones..


The 1M 3M and 6M should avoid the month where 12M falls
The 3M and 1M should skip the month where 6M and 12M falls
The 1M should skip the month where 3M , 6M and 12M falls..





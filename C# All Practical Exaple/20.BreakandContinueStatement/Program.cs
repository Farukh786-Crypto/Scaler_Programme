// break  = jump out of the closest enclosing loop or switch statement
// continue = skip the current iteration of the closest enclosing loop
// in continue statement, the control jumps to the loop condition by skipping below code after continue statement

int cal_goal = 50;
int gf_calls_up = 10;
int wife_calls_up = 5;
int cal;

for(cal = 0; cal < cal_goal; cal++)
{
    if(cal == gf_calls_up)
    {
        break; // stopping the loop early based upon certain condition i.e stop for loop
    }
    if(cal== wife_calls_up)
    {
        continue; // skipping the current iteration based upon certain condition i.e jump to above for loop condition
    }
}

if(gf_calls_up<cal_goal)
{
    Console.WriteLine("Going For Dinner with GF", +cal);
}
else
{
    Console.WriteLine("Workout complete", +cal);
}

Console.ReadKey();
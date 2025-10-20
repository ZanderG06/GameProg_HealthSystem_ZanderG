using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace GameProg_HealthSystem_ZanderG
{
    internal class Program
    {
        static int shield;
        static int health;
        static int lives;
        static int xp;
        static int level;
        static string healthStatus;

        static void Main(string[] args)
        {
            UnitTestHealthSystem();
            UnitTestXPSystem();

            level = 1;
            xp = 0;
            lives = 3;

            ShowHUD();
            Console.ReadKey(true);
            Console.Clear();

            TakeDamage(70);
            ShowHUD();
            Console.WriteLine("You took 70 damage");
            Console.ReadKey(true);
            Console.Clear();

            TakeDamage(80);
            ShowHUD();
            Console.WriteLine("You took 80 damage");
            Console.ReadKey(true);
            Console.Clear();

            RegenerateShield(15);
            ShowHUD();
            Console.WriteLine("You healed 15 Shield");
            Console.ReadKey(true);
            Console.Clear();

            Heal(20);
            ShowHUD();
            Console.WriteLine("You healed 20 health");
            Console.ReadKey(true);
            Console.Clear();

            TakeDamage(85);
            ShowHUD();
            Console.WriteLine("You took 85 damage");
            Console.ReadKey(true);
            Console.Clear();

            Revive();
            ShowHUD();
            Console.WriteLine("You lost a life");
            Console.ReadKey(true);
            Console.Clear();

            IncreaseXP(25);
            ShowHUD();
            Console.WriteLine("You gained 25 EXP");
            Console.ReadKey(true);
            Console.Clear();

            IncreaseXP(75);
            ShowHUD();
            Console.WriteLine("You gained 75 EXP");
            Console.WriteLine("You leveled up");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void UnitTestHealthSystem()
        {
            Debug.WriteLine("Unit testing Health System started...");

            // TakeDamage()

            // TakeDamage() - only shield
            shield = 100;
            health = 100;
            lives = 3;
            TakeDamage(10);
            Debug.Assert(shield == 90);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // TakeDamage() - shield and health
            shield = 10;
            health = 100;
            lives = 3;
            TakeDamage(50);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 60);
            Debug.Assert(lives == 3);

            // TakeDamage() - only health
            shield = 0;
            health = 50;
            lives = 3;
            TakeDamage(10);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 40);
            Debug.Assert(lives == 3);

            // TakeDamage() - health and lives
            shield = 0;
            health = 10;
            lives = 3;
            TakeDamage(25);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 0);
            Debug.Assert(lives == 3);

            // TakeDamage() - shield, health, and lives
            shield = 5;
            health = 100;
            lives = 3;
            TakeDamage(110);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 0);
            Debug.Assert(lives == 3);

            // TakeDamage() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            TakeDamage(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // Heal()

            // Heal() - normal
            shield = 0;
            health = 90;
            lives = 3;
            Heal(5);
            Debug.Assert(shield == 0);
            Debug.Assert(health == 95);
            Debug.Assert(lives == 3);

            // Heal() - already max health
            shield = 90;
            health = 100;
            lives = 3;
            Heal(5);
            Debug.Assert(shield == 90);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // Heal() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            Heal(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // RegenerateShield()

            // RegenerateShield() - normal
            shield = 50;
            health = 100;
            lives = 3;
            RegenerateShield(10);
            Debug.Assert(shield == 60);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // RegenerateShield() - already max shield
            shield = 100;
            health = 100;
            lives = 3;
            RegenerateShield(10);
            Debug.Assert(shield == 100);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 3);

            // RegenerateShield() - negative input
            shield = 50;
            health = 50;
            lives = 3;
            RegenerateShield(-10);
            Debug.Assert(shield == 50);
            Debug.Assert(health == 50);
            Debug.Assert(lives == 3);

            // Revive()

            // Revive()
            shield = 0;
            health = 0;
            lives = 2;
            Revive();
            Debug.Assert(shield == 100);
            Debug.Assert(health == 100);
            Debug.Assert(lives == 1);

            Debug.WriteLine("Unit testing Health System completed.");
            Console.Clear();
        }

        static void UnitTestXPSystem()
        {
            Debug.WriteLine("Unit testing XP / Level Up System started...");

            // IncreaseXP()

            // IncreaseXP() - no level up; remain at level 1
            xp = 0;
            level = 1;
            IncreaseXP(10);
            Debug.Assert(xp == 10);
            Debug.Assert(level == 1);

            // IncreaseXP() - level up to level 2 (costs 100 xp)
            xp = 0;
            level = 1;
            IncreaseXP(105);
            Debug.Assert(xp == 5);
            Debug.Assert(level == 2);

            // IncreaseXP() - level up to level 3 (costs 200 xp)
            xp = 0;
            level = 2;
            IncreaseXP(210);
            Debug.Assert(xp == 10);
            Debug.Assert(level == 3);

            // IncreaseXP() - level up to level 4 (costs 300 xp)
            xp = 0;
            level = 3;
            IncreaseXP(315);
            Debug.Assert(xp == 15);
            Debug.Assert(level == 4);

            // IncreaseXP() - level up to level 5 (costs 400 xp)
            xp = 0;
            level = 4;
            IncreaseXP(499);
            Debug.Assert(xp == 99);
            Debug.Assert(level == 5);

            Debug.WriteLine("Unit testing XP / Level Up System completed.");
            Console.Clear();
        }

        static void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                damage = 0;
            }

            int shieldDamage = damage;

            damage -= shield;
            shield -= shieldDamage;

            if (shield < 0)
            {
                shield = 0;
            }

            if(damage < 0)
            {
                damage = 0;
            }

            health -= damage;

            if(health <= 0)
            {
                health = 0;
            }
        }

        static void Heal(int hp)
        {
            if(hp < 0)
            {
                hp = 0;
            }
            
            health += hp;

            if (health > 100)
            {
                health = 100;
            }
        }

        static void RegenerateShield(int hp)
        {
            if(hp < 0)
            {
                hp = 0;
            }
            
            shield += hp;

            if(shield > 100)
            {
                shield = 100;
            }
        }

        static void Revive()
        {
            health = 100;
            shield = 100;
            lives--;
        }

        static void IncreaseXP(int exp)
        {
            xp += exp;

            if(xp >= 100 && level == 1)
            {
                level++;
                xp -= 100;
            }
            else if (xp >= 200 && level == 2)
            {
                level++;
                xp -= 200;
            }
            else if (xp >= 300 && level == 3)
            {
                level++;
                xp -= 300;
            }
            else if (xp >= 400 && level == 4)
            {
                level++;
                xp -= 400;
            }
        }

        static void ShowHUD()
        {
            if(health == 0)
            {
                healthStatus = "Dead";
            }
            else if (health <= 10)
            {
                healthStatus = "Imminent Danger";
            }
            else if (health <= 50)
            {
                healthStatus = "Badly Hurt";
            }
            else if (health <= 75)
            {
                healthStatus = "Hurt";
            }
            else if(health <= 99)
            {
                healthStatus = "Healthy";
            }
            else
            {
                healthStatus = "Perfect Health";
            }




            Console.WriteLine($"Health: {health}. Shield: {shield}. Lives: {lives}. Level: {level}. Exp: {xp}. Health Status: {healthStatus}.");
            Console.WriteLine(" ");
        }
    }
}

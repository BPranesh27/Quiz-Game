package QuizGames;

import java.util.*;

public class Numberguessing {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        Random rand = new Random();

        int number = rand.nextInt(50) + 1;
        int attempts = 0;

        System.out.println("=== Number Guessing Game ===");

        while (true) {
            System.out.print("Enter your guess (1–50): ");

            if (!sc.hasNextInt()) {
                System.out.println("Invalid input! Enter a number.");
                sc.next();
                continue;
            }

            int guess = sc.nextInt();
            attempts++;

            if (guess < number)
                System.out.println("Too low!");
            else if (guess > number)
                System.out.println("Too high!");
            else {
                System.out.println("Correct! Attempts: " + attempts);
                break;
            }
        }
        sc.close();
    }
}


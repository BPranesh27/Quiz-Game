package QuizGames;

import java.util.*;

public class MultiplicationQuiz {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        Random rand = new Random();
        int score = 0;

        System.out.println("=== Multiplication Quiz ===");

        for (int i = 0; i < 5; i++) {
            int a = rand.nextInt(10) + 1;
            int b = rand.nextInt(10) + 1;
            int answer = a * b;

            System.out.print(a + " x " + b + " = ");

            if (!sc.hasNextInt()) {
                System.out.println("Invalid input.");
                sc.next();
                continue;
            }

            int userAns = sc.nextInt();
            if (userAns == answer) {
                System.out.println("Correct!");
                score++;
            } else {
                System.out.println("Wrong! Correct answer: " + answer);
            }
        }

        System.out.println("Your Score: " + score + "/5");
        sc.close();
    }
}

package QuizGames;

import java.util.*;

public class GKQuiz {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        Map<String, String> questions = new LinkedHashMap<>();
        questions.put("What is the capital of India? ", "Delhi");
        questions.put("Which planet is known as the Red Planet? ", "Mars");
        questions.put("Who wrote the national anthem of India? ", "Tagore");

        int score = 0;
        System.out.println("=== General Knowledge Quiz ===");

        for (String q : questions.keySet()) {
            System.out.print(q);
            String user = sc.nextLine().trim();

            if (user.equalsIgnoreCase(questions.get(q))) {
                System.out.println("Correct!");
                score++;
            } else {
                System.out.println("Wrong! Correct answer: " + questions.get(q));
            }
        }

        System.out.println("Your Final Score: " + score + "/" + questions.size());
        sc.close();
    }
}


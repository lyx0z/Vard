#include <stdio.h>

int main(void) {
    const char* hero = "Kael";
    const char* boss = "The Hollow Warden";
    int max_hp = 100;
    int max_flasks = 3;
    int hp = max_hp;
    int boss_hp = max_hp;
    int flasks = max_flasks;
    const char* action = "Draws sword";
    printf("%s\n", "\n+--------------+\n|  BOSS FIGHT  |\n+--------------+");
    printf("%s\n", hero);
    printf("%s\n", "vs");
    printf("%s\n", boss);
    action = "Rising slash";
    boss_hp = 70;
    printf("%s\n", "[Turn 1]");
    printf("%s\n", action);
    printf("%d\n", boss_hp);
    action = "Warden slams the ground";
    hp = 25;
    printf("%s\n", "[Turn 2]");
    printf("%s\n", action);
    printf("%d\n", hp);
    action = "Drinks a flask";
    flasks = 2;
    hp = max_hp;
    printf("%s\n", "[Turn 3]");
    printf("%s\n", action);
    printf("%d\n", hp);
    printf("%d\n", flasks);
    action = "Final strike";
    boss_hp = 0;
    printf("%s\n", "[Turn 4]");
    printf("%s\n", action);
    printf("%d\n", boss_hp);
    printf("%s\n", "=== VICTORY ===");
    printf("%s\n", hero);
    printf("%s\n", "stands alone.");
    return 0;
}

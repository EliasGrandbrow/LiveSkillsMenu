# Manual in-game checks

Use a world where simulation continues with the Skills window open. Record the Valheim build, mod build, input mode, and actual result for each check.

## Passive XP and level changes

1. Arrange for summoned skeletons to attack a target. Open Skills with Blood Magic visible and check that its XP bar advances between hits.
2. Start near a level boundary and let the skeletons earn the next level. Compare the level label, base bar, and next-level progress with the values after reopening Skills. Compare the skill total if the UI exposes it.
3. Scroll away from the top and select a row with a gamepad. During another XP gain in an existing skill, check that the viewport and selected skill stay in place and the next directional input moves from that row.
4. On a character with no Blood Magic entry, arrange for the summons' first qualifying hit while Skills is open. Check that the row appears once with its name, icon, and tooltip, and that gamepad navigation can reach it. Reopen Skills and compare.

## Console checks

Use a test character in a solo world. Launch with `-console`, press F5, and enter `devcommands`. Run the following commands while Skills is open. Close only the console after each command and observe the existing Skills window.

| Action | Expected result |
| --- | --- |
| Enter `raiseskill Run 10`, then `raiseskill Run 5`. | The second command adds five levels to the existing Run row when below the cap. |
| Enter `resetskill Run`, then `raiseskill Run 10`. | Run disappears and returns as a single row at level 10. |
| With a scrollable list, scroll to the bottom and reset skills one at a time. | Record the resulting viewport and verify that the remaining rows are reachable. With a gamepad, navigation skips the removed rows. |
| Start with a short list and enter `raiseskill All 10`. | The new rows appear once each. Record the initial scrollbar position when the list becomes scrollable. |

Item and recipe tooltips can recreate a reset skill at level zero. Use Run for the removal check to avoid the crafting preview recreating an equipment skill.

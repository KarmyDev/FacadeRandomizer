using System.Collections.Generic;

namespace FacadeRandomizer;

public static class FacadeData
{
	// Before you ask, yes, those were manually picked from
	// facade's font bmp files by hand

	public static List<(int x, int y, int w, int h)> UpperCaseLetters =
	[
		( 10,  15,  64, 71), // Letter A
		( 83,  15,  66, 71), // Letter B
		(161,  15,  71, 73), // Letter C
		(236,  15,  69, 71), // Letter D
		(314,  15,  71, 71), // Letter E
		(390,  15,  60, 73), // Letter F
		(  9, 103,  74, 69), // Letter G
		( 94, 103,  67, 71), // Letter H
		(169, 101,  41, 71), // Letter I
		(216, 103,  59, 69), // Letter J
		(286, 103,  65, 68), // Letter K
		(361, 102,  59, 70), // Letter L
		(426, 102,  79, 71), // Letter M
		( 11, 188,  66, 71), // Letter N
		( 86, 187,  70, 71), // Letter O
		(169, 187,  60, 72), // Letter P
		(233, 187,  75, 82), // Letter Q
		(315, 187,  70, 73), // Letter R
		(389, 187,  62, 72), // Letter S
		(  6, 272,  66, 74), // Letter T
		( 78, 273,  70, 73), // Letter U
		(153, 273,  70, 72), // Letter V
		(228, 274,  84, 69), // Letter W
		(321, 273,  68, 71), // Letter X
		(  7, 359,  64, 72), // Letter Y
		( 77, 360,  64, 73), // Letter Z
	];

	public static List<(int x, int y, int w, int h)> LowerCaseLetters =
	[
		(2, 14, 52, 53), // Letter a
		(63, 0, 58, 69), // Letter b
		(128, 14, 55, 54), // Letter c
		(193, 2, 56, 66), // Letter d
		(259, 14, 51, 55), // Letter e
		(319, 0, 46, 68), // Letter f
		(368, 13, 52, 69), // Letter g
		(430, 1, 59, 70), // Letter h
		(2, 83, 31, 68), // Letter i
		(34, 83, 43, 84), // Letter j
		(88, 82, 59, 69), // Letter k
		(155, 81, 37, 72), // Letter l
		(201, 96, 80, 57), // Letter m
		(291, 96, 61, 57), // Letter n
		(363, 98, 51, 52), // Letter o
		(424, 98, 57, 68), // Letter p
		(1, 185, 56, 68), // Letter q
		(63, 183, 47, 54), // Letter r
		(120, 184, 48, 54), // Letter s
		(178, 173, 44, 64), // Letter t
		(228, 182, 63, 56), // Letter u
		(300, 184, 54, 53), // Letter v
		(361, 182, 71, 55), // Letter w
		(439, 184, 56, 53), // Letter x
		(1, 271, 53, 66), // Letter y
		(61, 270, 50, 53), // Letter z
		(118, 254, 58, 71), // Letter 0
		(192, 254, 47, 70), // Letter 1
		(256, 254, 55, 71), // Letter 2
		(324, 254, 54, 70), // Letter 3
		(389, 254, 58, 69), // Letter 4
		(459, 252, 53, 73), // Letter 5
		(1, 340, 54, 69), // Letter 6
		(67, 339, 56, 68), // Letter 7
		(133, 340, 58, 70), // Letter 8
		(202, 340, 56, 70), // Letter 9
		(272, 340, 31, 69), // Letter !
		(313, 338, 55, 73), // Letter ?
		(377, 381, 32, 29), // Letter .
		(421, 380, 37, 41), // Letter ,
		(468, 341, 39, 34), // Letter "
		(1, 429, 24, 30), // Letter '
		(42, 440, 29, 66), // Letter ;
		(88, 441, 27, 55), // Letter :
		(132, 425, 34, 86), // Letter (
		(174, 426, 32, 83), // Letter )
		(220, 455, 38, 24), // Letter -
	];

	// Here are curated filenames of textures found in the game
	// doesn't include font images
	public static List<string> CuratedTextureNames =
	[
		"answeringmachine.bmp",
		"ashtray.bmp",
		"bedroomdoor.bmp",
		"beer_dark_hold1.bmp",
		"beer_dark_hold100.bmp",
		"beer_dark_hold33.bmp",
		"beer_dark_hold66.bmp",
		"beer_dark_pdrink1.bmp",
		"beer_dark_pdrink100.bmp",
		"beer_dark_pdrink33.bmp",
		"beer_dark_pdrink66.bmp",
		"beer_light_hold1.bmp",
		"beer_light_hold100.bmp",
		"beer_light_hold33.bmp",
		"beer_light_hold66.bmp",
		"beer_light_pdrink1.bmp",
		"beer_light_pdrink100.bmp",
		"beer_light_pdrink33.bmp",
		"beer_light_pdrink66.bmp",
		"blackstripes.bmp",
		"brassbull.bmp",
		"cola_hold1.bmp",
		"cola_hold100.bmp",
		"cola_hold33.bmp",
		"cola_hold66.bmp",
		"cola_pdrink1.bmp",
		"cola_pdrink100.bmp",
		"cola_pdrink33.bmp",
		"cola_pdrink66.bmp",
		"dots.bmp",
		"drink.bmp",
		"eightball.bmp",
		"eightball2.bmp",
		"eightballfadein.bmp",
		"eightballmessages.bmp",
		"elevator.bmp",
		"elevatorButton.bmp",
		"frontdoor.bmp",
		"gownsketch1.bmp",
		"gownsketch3.bmp",
		"gownsketch4.bmp",
		"instr_arrowkeys.bmp",
		"instr_keyboard.bmp",
		"instr_mouse.bmp",
		"juice_hold1.bmp",
		"juice_hold100.bmp",
		"juice_hold33.bmp",
		"juice_hold66.bmp",
		"juice_pdrink1.bmp",
		"juice_pdrink100.bmp",
		"juice_pdrink33.bmp",
		"juice_pdrink66.bmp",
		"label_logo.bmp",
		"liquor_clear_hold1.bmp",
		"liquor_clear_hold100.bmp",
		"liquor_clear_hold33.bmp",
		"liquor_clear_hold66.bmp",
		"liquor_clear_pdrink1.bmp",
		"liquor_clear_pdrink100.bmp",
		"liquor_clear_pdrink33.bmp",
		"liquor_clear_pdrink66.bmp",
		"liquor_empty_hold.bmp",
		"liquor_empty_pdrink.bmp",
		"liquor_scotch_hold1.bmp",
		"liquor_scotch_hold100.bmp",
		"liquor_scotch_hold33.bmp",
		"liquor_scotch_hold66.bmp",
		"liquor_scotch_pdrink1.bmp",
		"liquor_scotch_pdrink100.bmp",
		"liquor_scotch_pdrink33.bmp",
		"liquor_scotch_pdrink66.bmp",
		"littlepainting.bmp",
		"martini_classic_hold1.bmp",
		"martini_classic_hold100.bmp",
		"martini_classic_hold33.bmp",
		"martini_classic_hold66.bmp",
		"martini_classic_pdrink1.bmp",
		"martini_classic_pdrink100.bmp",
		"martini_classic_pdrink33.bmp",
		"martini_classic_pdrink66.bmp",
		"martini_cosmo_hold1.bmp",
		"martini_cosmo_hold100.bmp",
		"martini_cosmo_hold33.bmp",
		"martini_cosmo_hold66.bmp",
		"martini_cosmo_pdrink1.bmp",
		"martini_cosmo_pdrink100.bmp",
		"martini_cosmo_pdrink33.bmp",
		"martini_cosmo_pdrink66.bmp",
		"martini_empty_hold.bmp",
		"martini_empty_pdrink.bmp",
		"nyc.bmp",
		"painting1.bmp",
		"phoneheld.bmp",
		"phoneontable.bmp",
		"pint_empty_hold.bmp",
		"pint_empty_pdrink.bmp",
		"plant.bmp",
		"post_its.bmp",
		"redCurtain.bmp",
		"redwinebottle.bmp",
		"rug.bmp",
		"thinstripes.bmp",
		"tipjar.bmp",
		"trinket1.bmp",
		"trinket2.bmp",
		"trinket3.bmp",
		"trinket4.bmp",
		"trinket5.bmp",
		"trinket6.bmp",
		"trinket7.bmp",
		"trinket8.bmp",
		"tuscany.bmp",
		"water_hold1.bmp",
		"water_hold100.bmp",
		"water_hold33.bmp",
		"water_hold66.bmp",
		"water_pdrink1.bmp",
		"water_pdrink100.bmp",
		"water_pdrink33.bmp",
		"water_pdrink66.bmp",
		"weddingpic.bmp",
		"whitecabinetdoor.bmp",
		"whitecabinetdoor2.bmp",
		"whitewinebottle.bmp",
		"wine_empty_hold.bmp",
		"wine_empty_pdrink.bmp",
		"wine_red_hold1.bmp",
		"wine_red_hold100.bmp",
		"wine_red_hold33.bmp",
		"wine_red_hold66.bmp",
		"wine_red_pdrink1.bmp",
		"wine_red_pdrink100.bmp",
		"wine_red_pdrink33.bmp",
		"wine_red_pdrink66.bmp",
		"wine_white_hold1.bmp",
		"wine_white_hold100.bmp",
		"wine_white_hold33.bmp",
		"wine_white_hold66.bmp",
		"wine_white_pdrink1.bmp",
		"wine_white_pdrink100.bmp",
		"wine_white_pdrink33.bmp",
		"wine_white_pdrink66.bmp",
		"yellowwindow2.bmp",
		"yellowwindow3.bmp",
	];

	public static List<string> FontFilenames =
	[
		"yellowfont.bmp",
		"yellowfont2.bmp",
	];
}
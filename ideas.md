# Ideas

These ideas are ordered in terms of priority. Your task is to help me flesh them out by asking clarifying questions and producing a complete ticket that I can give to a fresh Claude context.

## 3. Discoverability

Presumably these three features can be done together, even if split across 3 or more PRs.

### a. Paginated food browser

As a user, from the home page, I want to be able to browse all existing food items in the planner. I want the food to appear as a paginated table including macronutrient information like in the add/edit tables. 

The style of this table should be consistent with the other tables. 

I want to be able to click a pencil button in the row to open an 'edit food' popup. I should also easily be able to add a me food from the table too.

### b. Paginated meal browser

Same as food above.

### c. Paginated meal plan browser

Same as food above.

## 4. Ordering items

As a user, I would like to be able to reorder food within meals (both in a template meal and a meal plan meal) and meals within meal plans. Currently the system uses an arbitrary order which needs investigating and replacing.

## 5. Import and export data as JSON

As a user, I would like to be able to import and export food, meals, and meal plans as JSON or some other format that we investigate and may determine to be better-suited.

I think that there should be a separate import/export page for this process, since this is a more advanced user flow. Correct me if I'm wrong.

## 6. Export data as PDF and/or image

As a user, I would like to download a PDF and/or an image containing a snapshot of a meal or meal plan to be saved outside of the application.

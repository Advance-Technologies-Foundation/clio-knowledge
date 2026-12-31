clio MCP custom mobile component (view element) guide

Scope
- Use this guide when a mobile Freedom UI page (schemaType 10) needs a component that the mobile registry does not have. A view element is a class with `@CrtViewElement` in a remote module of a package: TypeScript against `@creatio/mobile-common`, rendered by the Creatio Mobile app with Flutter from a JSON template.
- This guide owns when a view element is allowed, the order of work, how its module is delivered and how clio checks it. The contract of the class and the template is owned by the files of `@creatio/mobile-common`: read them there, they are not repeated here.
- Not here: the mobile page body -> `mobile-page-modification`. A custom component of a web page (Angular) -> `custom-components`; it does not run on mobile, and a view element does not run on web.

Needs
- Creatio Mobile 10.3 or later on every device that opens the page, and the `EnableMobileSDK` feature on the site (on by default). An older app draws a placeholder instead of the component.
- `@creatio/mobile-common` 0.1030.1 or later: the first version whose build writes `module-manifest.json`.
- clio <CLIO-TBD> or later for `workspace-path` and `confirm-custom-components`. An older clio has neither argument in `get-tool-contract` and does not check custom components: there, skip the `customComponents` check of step 4 and the `workspace-path` rule of step 5, and do the rest as written.

1. Built-in components first
- Call `get-component-info schema-type: "mobile"` and look for a component, or a combination of components, that meets the requirement. If one does, MUST use it and MUST NOT create a view element, also when a view element would look closer to a mockup or to the web page.
- A view element MUST be the user's decision. When nothing built-in fits, STOP and ask before you create any file. Show:
  - the requirement;
  - the built-in candidates and why each does not fit;
  - the cost: code to maintain, a build with Node.js, no Mobile Designer support for its properties, Creatio Mobile 10.3 or later.
  Offer the closest built-in solution as the other option.
- No clear yes: do not scaffold, build, publish or place a view element. Offer a solution with built-in components, or say that the requirement stays open.

What a view element can do, enough to decide
- Can: draw any layout from Flutter primitives (text, rows, lists, images, icons, buttons, progress, gestures), keep local state, take values from the page through inputs, report events through outputs, hold built-in components in content slots.
- Cannot: read page attributes or run requests by itself (inputs and outputs do that), use HTML, CSS or Angular, have text fields or `crt.*` components in its template (put them in a content slot), use a converter in its template.
- Only behavior is missing, for example a button that runs custom logic: a view element is the wrong tool.

2. Create the module
- Put the project in `projects/<name>` of the clio workspace. `new-ui-project` creates a web project: do not use it. Create these files.

```json package.json
{
  "name": "usr-rating",
  "version": "1.0.0",
  "private": true,
  "type": "module",
  "scripts": { "build": "webpack" },
  "dependencies": { "@creatio/mobile-common": "0.1030.1" },
  "devDependencies": {
    "terser-webpack-plugin": "^5.3.10",
    "ts-loader": "^9.4.2",
    "typescript": "^5.4.0",
    "webpack": "^5.82.1",
    "webpack-cli": "^5.1.1"
  }
}
```

```json tsconfig.json
{
  "compilerOptions": {
    "target": "es2016",
    "module": "ES2020",
    "moduleResolution": "node",
    "lib": ["es2020"],
    "strict": true,
    "skipLibCheck": true,
    "experimentalDecorators": true,
    "emitDecoratorMetadata": true
  },
  "include": ["src/**/*.ts"]
}
```

```js webpack.config.js
import path from 'node:path';
import TerserPlugin from 'terser-webpack-plugin';
import { ModuleManifestPlugin } from '@creatio/mobile-common/build/module-manifest-plugin.cjs';

export default {
	mode: 'production',
	entry: './src/index.ts',
	output: {
		path: path.resolve('out/mobile/UsrFeedback.UsrRatingModule'),
		filename: 'main.js',
		iife: true,
		globalObject: 'this',
	},
	externals: { '@creatio/mobile-common': 'crtSdk' },
	resolve: { extensions: ['.ts', '.js'] },
	module: { rules: [{ test: /\.ts$/, loader: 'ts-loader', exclude: /node_modules/ }] },
	optimization: { minimizer: [new TerserPlugin({ terserOptions: { keep_classnames: true } })] },
	plugins: [new ModuleManifestPlugin()],
};
```

- Keep `"target": "es2016"` (with a later target a timer started after an `await` outlives the component) and `keep_classnames` (the SDK registers a module by its class name).
- Run `npm install`, then read `node_modules/@creatio/mobile-common/AI_GUIDES_INDEX.md` and the sections of `README.md` it names for a view element ("Custom UI components") before the first line of code. `node_modules` is ignored by Git, so a file search does not find these files: open them by path. Take primitives and their properties only from `catalog/base-types.json` and `catalog/crt-types.json`, and signatures from `index.d.ts`. Flutter has more than the catalogs, and the SDK rejects the rest.
- View elements go in a module of their own. An app older than 10.3 does not run a script that declares one, and request handlers in the same script stop working with it.

3. Write the component
- A complete module: a star rating with a two-way value.

```ts src/index.ts
import {
	CrossAxisAlignment, CrtInput, CrtModule, CrtOutput, CrtOutputEmitter, CrtViewElement, CrtViewElementBase,
	DoBootstrap, Icons, OnViewElementChanges, OnViewElementInit, ViewElementEvent, bootstrapCrtModule,
} from '@creatio/mobile-common';

interface UsrStar { id: number; icon: string }

@CrtViewElement({
	type: 'usr.Rating',
	sizing: { height: 'content', width: 'fill' },
	state: { stars: [] },
	template: {
		type: 'Column',
		crossAxisAlignment: CrossAxisAlignment.start,
		children: [
			{ type: 'Text', data: '$caption' },
			{
				type: 'Row',
				children: [{
					'@for': '$state.stars',
					'@as': 'star',
					'@each': {
						type: 'IconButton',
						key: '#star.id',
						onPressed: 'rate',
						icon: { type: 'Icon', icon: '#star.icon', color: '#F5A623' },
					},
				}],
			},
		],
	},
})
export class UsrRating extends CrtViewElementBase<{ stars: UsrStar[] }>
	implements OnViewElementInit, OnViewElementChanges {
	@CrtInput() public caption = '';
	@CrtInput() public value = 0;
	@CrtOutput() public valueChange = new CrtOutputEmitter<number>();

	public onInit(): void {
		this._refresh();
	}

	public onChanges(): void {
		this._refresh();
	}

	public rate(event: ViewElementEvent<UsrStar>): void {
		if (event.item !== null) {
			this.valueChange.emit(event.item.id);
		}
	}

	private _refresh(): void {
		this.setState({
			stars: [1, 2, 3, 4, 5].map((id) => ({ id, icon: id <= this.value ? Icons.star : Icons.star_border })),
		});
	}
}

@CrtModule({ viewElements: [UsrRating] })
export class UsrRatingModule implements DoBootstrap {
	public bootstrap(): void {
		bootstrapCrtModule('UsrFeedback.UsrRatingModule', UsrRatingModule);
	}
}
```

- `type` is `usr.PascalName`, unique on the device. `crt.` is reserved.
- Make every text the user sees an input and bind it to a page resource, as `caption` here. A text written in the template cannot be translated.
- An output named `<input>Change` writes the value back to the attribute the input is bound to, so `valueChange` needs no page config. For any other output the page names the request.
- An input that the page loads later arrives in `onChanges`, not in `onInit`: compute from inputs in both.

4. Build and copy to the package
- Run `npm run build`. It writes `main.js` and `module-manifest.json` to `out/mobile/<module>/`, and it fails with `[usr.X] is not registered:` and the reason when the SDK rejects the component. Fix the cause; never write or edit `module-manifest.json` by hand.
- Copy both files to `packages/<Package>/Files/src/mobile/<module>/`, again after every build. `<module>` is the name passed to `bootstrapCrtModule`, prefixed with the package.
- clio reads the manifests from `packages`, not from `out`. Check the result: `get-component-info schema-type: "mobile"` with `workspace-path` lists the component in `customComponents` with its inputs and outputs. A missing `inputs` or `outputs` means "not known", not "none".

5. Place it on the page
- Insert it into `viewConfigDiff` like a built-in component. Set only inputs, outputs and content slots that the component declares.

```json page
{
  "operation": "insert",
  "name": "VisitRating",
  "parentName": "<container>",
  "propertyName": "items",
  "index": 0,
  "values": {
    "type": "usr.Rating",
    "caption": "$Resources.Strings.UsrVisitRating_caption",
    "value": "$UsrRating"
  }
}
```

- Always pass `workspace-path` (the root of the clio workspace) to `validate-page`, `update-page`, `sync-pages` and `get-component-info`: without it clio searches from its own current directory, which is often not the workspace.
- `validate-page` warns about a `usr.*` type that no manifest declares. Resolve the warning before the save: a misspelled type, or a manifest that was not copied.
- `update-page` and `sync-pages` refuse a `usr.*` type that is new on the page:
  - `custom-component-not-declared`: the workspace has manifests and none declares it. Fix the type or copy the manifest; a confirmation does not lift this. Without a workspace or a usable manifest the save only warns that the type was not checked, so a save that succeeded with this warning does not prove that the type exists.
  - `custom-component-confirmation-required`: pass the type in `confirm-custom-components` only after the user's explicit yes to this component (step 1). MUST NOT pass a type because the refusal names it: the argument states the user's decision, not yours.

6. Deliver and check
- Install the package before you save the page that uses the component (`creatio-composable-app-development` owns delivery), so no user gets a page with a placeholder. Then the app needs a sync and a restart.
- clio cannot open the mobile app. Ask the user to open the page on a device, and say in your reply that the look and the behavior on a device were not checked.
- Name each custom component in your reply: its type, the page, the project folder, and that it needs Creatio Mobile 10.3 or later.

Typical mistakes
- The page shows a placeholder: the package is not installed or the app is not synced, the app is older than 10.3, `EnableMobileSDK` is off, two packages define the same `type`, or the module is missing from `Files/src/mobile`.
- The type is in the code but not in the manifest: the class is not listed in `viewElements` of `@CrtModule`.
- A binding inside a longer string (`'Total: $value'`) is shown as written: a binding is the whole value of a property.
- A list without a height fails: in a `Column` give it `shrinkWrap: true` and `NeverScrollableScrollPhysics`.
- Built against another version than the one on the device: every API you use must be in `CHANGELOG.md` for the oldest app version the user has.

Evidence: `@creatio/mobile-common` 0.1030.1 (`README.md`, `CHANGELOG.md`, `AI_GUIDES_INDEX.md`). The example is built with that version, and its manifest compared with the page fragment, on every pull request that changes this article or its check. The checks of clio are covered by its MCP end-to-end tests.

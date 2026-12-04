namespace CertExam_Studios_AlterNETUI_Test;

internal static class TableEditorPage
{
    internal const string Html = """
        <!doctype html>
        <html lang="en">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width,initial-scale=1">
          <meta http-equiv="Content-Security-Policy" content="default-src 'none'; style-src 'unsafe-inline'; script-src 'unsafe-inline'; img-src data: blob:; base-uri 'none'; form-action 'none'">
          <title>CertExam Studio</title>
          <style>
            * { box-sizing: border-box }
            body { margin: 0; background: #f2f4f8; color: #242a3d; font: 16px "Segoe UI", sans-serif }

            .editor { min-height: 160px; padding: 18px; background: white; border: 1px solid #b5bdd0; border-radius: 8px; overflow: auto }
            .editor-frame { position: relative }
            #hotspot-dialog { width: min(1100px, 92vw); height: min(720px, 88vh); overflow: auto }
            #hotspot-dialog h2 { margin-top: 0 }
            #hotspot-dialog[data-placement] { width:min(1500px,92vw); height:84vh; border:1px solid #b7afc6; border-radius:10px }
            #placement-tabs, #placement-tools { display:flex; flex-wrap:wrap; gap:6px; margin:8px 0 }
            #placement-tabs [aria-selected=true] { background:#e4d9fa; border-color:#665986 }
            [data-placement] #answer-area-layout { display:grid; grid-template-columns:minmax(0,1fr) minmax(210px,28%); gap:12px }
            [data-placement] #answer-area-scroller { overflow:auto; height:48vh; border:1px solid #ded6ea; padding:8px; background:#f7f3fb }
            [data-placement] #hotspot-region-list { overflow:auto; max-height:48vh; margin:0 }
            [data-placement] #hotspot-region-list input { max-width:110px }
            .hotspot-editor-region[data-active] { z-index:1; overflow:visible; outline:2px solid #38226e }
            #placement-size { margin:8px 0 }
            #placement-size input { width:72px }
            #designer-candidate { width:min(1000px,87vw); max-height:85vh; overflow:auto; border:1px solid #665986; border-radius:8px }
            #designer-candidate::backdrop { background:#242a3d80 }
            #designer-candidate h2 { margin-top:0 }
            #placement-image-frame { position:absolute; inset:0; outline:1px solid #665986; pointer-events:none }
            #placement-image-frame .resize-dot { pointer-events:auto; touch-action:none }
            .resize-dot { position:absolute; width:9px; height:9px; border:1px solid #38226e; background:white; transform:translate(-50%,-50%) }
            .editor-crop { position:absolute; inset:0; overflow:hidden; pointer-events:none }
            @media(max-width:700px) {
              [data-placement] #answer-area-layout { grid-template-columns:1fr }
              [data-placement] #answer-area-scroller { height:30vh }
              [data-placement] #hotspot-region-list { max-height:20vh }
            }
            #hotspot-editor-board { position: relative; max-width: 100%; outline: 1px solid #b7afc6;
              background: white; cursor: crosshair; touch-action: none; user-select: none; margin: 12px 0; }
            #hotspot-editor-board img { position: absolute; width: 100%; height: 100%; pointer-events: none; }
            .hotspot-editor-region { position: absolute; box-sizing: border-box; border: 2px solid #594897;
              background: #59489726; color: #20134e; font-weight: 700; pointer-events: none; overflow: hidden; }
            .hotspot-editor-region[data-correct] { border-color: #176339; background: #17633935; }
            #hotspot-region-list { padding-left: 28px }
            #hotspot-region-list li { margin: 5px 0 }
            #hotspot-region-list label { display: inline-flex; align-items: center; margin-right: 8px; gap: 3px }
            #hotspot-editor-error { color: #9a2c29 }
            .editor[contenteditable="true"] { resize: vertical }
            .editor-resize-edge { position: absolute; bottom: 0; left: 2px; right: 17px; height: 8px;
              border: 0; border-bottom: 2px solid #b5bdd0; background: transparent; padding: 0;
              border-radius: 0; cursor: ns-resize; touch-action: none }
            .editor-resize-edge:hover, .editor-resize-edge:focus-visible { background: #e8e6f6; border-color: #5f50a8 }
            .editor[contenteditable="false"] + .editor-resize-edge { display: none }
            .editor:focus { outline: 2px solid #5f50a8 }
            .editor[contenteditable="false"] { border-color: transparent; border-radius: 0 }
            .editor table { border-collapse: collapse; max-width: 100% }
            .editor td, #document th { padding: 4px 8px }
            .editor img { max-width: 100%; height: auto }
            .editor[contenteditable="true"] img, .editor[contenteditable="false"] a[href] { cursor: pointer }
            #crop-layer { position: absolute; inset: 0; overflow: hidden }
            #crop-region { position: absolute; outline: 2px solid #5f50a8; box-shadow: 0 0 0 100vmax #242a3d90; pointer-events: auto; cursor: move; touch-action: none }
            #crop-region .image-resize-handle { width: 22px; height: 22px }
            #image-selection[data-cropping] > .image-resize-handle { display: none }
            #image-menu { position: fixed; z-index: 2; padding: 4px; border: 1px solid #b5bdd0;
              max-height: 100vh; overflow: auto; border-radius: 8px; background: white; box-shadow: 0 4px 12px #242a3d30 }
            #image-menu button:not([hidden]) { display: block; width: 100%; text-align: left; white-space: nowrap;
              border: 0; border-radius: 4px }
            #image-menu button:disabled:hover { background: white }
            #image-menu { max-height: 100vh; overflow: auto }
            #image-menu button[aria-expanded] { display: flex; justify-content: space-between; gap: 20px }
            #image-menu button[aria-expanded]::after { content: '›' }
            #image-menu button[aria-expanded="true"] { background: #e8e6f6 }
            #image-menu .menu-section { position: fixed; padding: 4px; min-width: 130px;
              max-width: 100vw; max-height: 100vh; overflow: auto; border: 1px solid #b5bdd0;
              border-radius: 8px; background: white; box-shadow: 0 4px 12px #242a3d30 }
            #font-menu label { display: flex; justify-content: space-between; align-items: center; gap: 8px; padding: 3px 8px }
            #font-menu select { max-width: 150px }
            #image-selection { position: fixed; outline: 2px solid #5f50a8; pointer-events: none }
            .image-resize-handle { position: absolute; width: 16px; height: 16px;
              border: 2px solid white; border-radius: 3px; background: #5f50a8;
              pointer-events: auto; touch-action: none }
            .image-resize-handle[data-corner="nw"] { left: -7px; top: -7px; cursor: nwse-resize }
            .image-resize-handle[data-corner="ne"] { right: -7px; top: -7px; cursor: nesw-resize }
            .image-resize-handle[data-corner="sw"] { left: -7px; bottom: -7px; cursor: nesw-resize }
            .image-resize-handle[data-corner="se"] { right: -7px; bottom: -7px; cursor: nwse-resize }

            button, select, input { font: inherit; color: #242a3d; background: white; border: 1px solid #b5bdd0;
              border-radius: 6px; padding: 6px 10px; cursor: pointer }
            button:hover { background: #e8e6f6 }
            button:focus-visible { outline: 2px solid #5f50a8; outline-offset: 1px }
            button:disabled { opacity: .5; cursor: default }
            .format-field { display: inline-flex; align-items: center; gap: 6px; font-size: 14px }
            .format-field input { width: 44px; height: 34px; padding: 3px }
            h2 { font-size: 19px; margin: 18px 0 8px }
            #status { min-height: 1.4em; color: #505970 }
            #print-options-dialog { width: min(560px, 94vw); max-height: 90vh; border: 1px solid #e2ddeb; border-radius: 12px; color: inherit }
            #print-options-dialog::backdrop, #autosave-dialog::backdrop { background: #242a3d80 }
            #autosave-dialog { max-width: 90vw; border: 1px solid #e2ddeb; border-radius: 12px; color: inherit }
            #autosave-dialog h2 { margin-top: 0 }
            #print-options-dialog h2 { margin-top: 0 }
            #print-options-form label { display: block; margin: 5px 0 }
            #print-options-form fieldset { border: 1px solid #e2ddeb; margin: 8px 0 }
            #print-sources { max-height: 155px; overflow: auto }
            #exam-navigation:not([hidden]) { display: flex; align-items: center; gap: 8px; flex-wrap: wrap }
            #exam-navigation input { width: 90px }
            #exam-title { margin-right: 8px }
            [hidden] { display: none !important }
            body { min-height: 100vh; display: flex; flex-direction: column; color: #1b1051; background: #f4eff9;
              font: 14px "Segoe UI", "Liberation Sans", sans-serif }
            .menu-bar { display: flex; flex-wrap: wrap; align-items: center; gap: 4px; padding: 5px 13px;
              color: white; background: linear-gradient(110deg,#382380,#2b196f); z-index: 3 }
            .menu-bar details { position: relative }
            .menu-bar summary { display: block; padding: 6px 10px; border-radius: 6px; cursor: pointer }
            .menu-bar summary::-webkit-details-marker { display: none }
            .menu-bar summary:hover, .menu-bar details[open] summary { background: #ffffff26 }
            .menu-items { position: absolute; top: 100%; left: 0; min-width: 176px; padding: 5px; color: #1b1051;
              background: white; border: 1px solid #e2ddeb; border-radius: 9px; box-shadow: 0 5px 14px #2b196f30 }
            .menu-items hr { border: 0; border-top: 1px solid #e2ddeb; margin: 4px 0 }
            .menu-items kbd { float: right; margin-left: 16px; color: #565067; font: inherit; font-size: .85em }
            .recent-heading { margin: 4px 8px; color: #565067; font-size: .85em; font-weight: 600 }
            #recent-exams button { max-width: 340px; overflow: hidden; text-overflow: ellipsis }
            .menu-items button { display: block; width: 100%; white-space: nowrap; border: 0; text-align: left }
            .toolbar, .format-toolbar, .explorer-actions, .explorer-find {
              display: flex; align-items: center; flex-wrap: wrap; gap: 6px }
            .toolbar { padding: 5px 12px; background: #fdfcfe; border-bottom: 1px solid #e2ddeb }
            .toolbar-group { display: flex; align-items: center; flex-wrap: wrap; gap: 5px; min-width: 0 }
            .toolbar-group + .toolbar-group { border-left: 1px solid #d6cede; padding-left: 7px }
            .toolbar-group button { min-height: 31px; padding: 3px 8px }
            .toolbar-group .toolbar-icon { display: inline-grid; place-items: center; width: 33px; padding: 0 }
            .toolbar-icon svg { width: 18px; height: 18px; stroke-width: 1.5; pointer-events: none }

            .format-toolbar { padding: 5px 6px; gap: 5px; background: #f7f3fb;
              border: 1px solid #e2ddeb; border-radius: 6px; margin: 10px 0 }
            .format-group { display: inline-flex; align-items: center; gap: 2px }
            .format-group + .format-group { border-left: 1px solid #d6cede; padding-left: 6px }
            .format-group .format-icon { width: 28px; height: 28px; padding: 0; border-color: transparent;
              display: inline-grid; place-items: center; background: transparent; font-size: 15px }
            .format-group .format-icon:hover { background: #eee4f9 }
            .format-group .format-icon[aria-pressed="true"] { background: #e4d9fa; border-color: #b7afc6 }
            .format-group select { height: 28px; padding: 2px 5px }
            .format-group [data-format="fontName"] { width: 142px }
            .format-group [data-format="fontSize"] { width: 88px }
            .format-group input[type="color"] { width: 28px; height: 28px; padding: 3px }
            .paragraph-lines { display: grid; gap: 2px; width: 14px }
            .paragraph-lines i { width: 100%; height: 1px; background: currentColor }
            .paragraph-lines i:nth-child(even) { width: 65% }
            [data-command="justifyCenter"] .paragraph-lines { justify-items: center }
            [data-command="justifyRight"] .paragraph-lines { justify-items: end }
            .explorer-actions, .explorer-find { padding: 8px 10px 0 }
            .explorer-actions .explorer-icon {
              display: inline-grid; place-items: center; width: 29px; height: 29px; padding: 0 }
            .explorer-icon svg { width: 16px; height: 16px; pointer-events: none }
            .explorer-find input { flex: 1; width: 0; min-width: 90px; cursor: text }
            #question-tabs { display: flex; flex: 0 0 auto; flex-wrap: wrap; gap: 3px;
              padding: 0 5px 4px; background: #f4eff9; border-top: 1px solid #c9bfdc }
            #question-tabs [role="tab"] { margin-top: -1px; padding: 5px 12px; border-radius: 0 0 6px 6px;
              border: 1px solid #c9bfdc; background: #e9e1f9 }
            #question-tabs [aria-selected="true"] { border-top-color: white; color: #281852;
              background: white; font-weight: 600 }
            .status-bar { display: flex; flex-wrap: wrap; align-items: center; gap: 0;
              padding: 5px 12px; border-top: 1px solid #e2ddeb; background: #fdfcfe; color: #505970; font-size: 12px }
            .status-bar > span + span { border-left: 1px solid #e2ddeb; margin-left: 9px; padding-left: 9px }
            #welcome { min-height: 100%; display: flex; align-items: center; justify-content: center; text-align: center; padding: 24px }
            #welcome h1 { margin: 0; font-size: 32px; letter-spacing: -.02em }
            #welcome p { color: #505970; margin: 11px 0 20px }
            #welcome-new { background: #408e85; border-color: #36877e; color: white; padding: 9px 15px; font-weight: 600 }
            #welcome-new:hover { background: #007b70 }
            button, select, input { border-color: #b7afc6 }
            button:hover { background: #f4efff }
            button:focus-visible, input:focus-visible { outline-color: #007b70 }
            #create-question { background: #38268d; border-color: #38268d; color: white }
            #question-type-dialog { width: min(420px, 92vw); color: inherit;
              border: 1px solid #e2ddeb; border-radius: 12px }
            #question-type-dialog::backdrop { background: #242a3d80 }
            #question-type-dialog h2 { margin-top: 0 }
            #question-type-dialog label { display: block; margin: 12px 0 }
            #answer-options label { display: flex; align-items: center; gap: 8px; margin: 6px 0 }
            #answer-options input[type="text"] { flex: 1; min-width: 0; cursor: text }
            #question-answers[data-preview] input[name="correct-answer"] { visibility: hidden }
            #workspace { flex: 1; display: grid; grid-template-columns: var(--sidebar-width, clamp(228px, 22%, 295px)) 10px minmax(0, 1fr);
              column-gap: 2px; row-gap: 12px; padding: 12px; min-height: 0 }
            #sidebar-resize, #explorer-resize { padding: 0; border: 0; background: transparent; touch-action: none }
            #sidebar-resize { cursor: ew-resize }
            #explorer-resize { cursor: ns-resize; min-height: 10px }
            #sidebar-resize:hover, #sidebar-resize:focus-visible,
            #explorer-resize:hover, #explorer-resize:focus-visible { background: #e4d9fa }
            #sidebar-resize::after, #explorer-resize::after { content: ''; display: block; margin: auto; background: #b7afc6; border-radius: 4px }
            #sidebar-resize::after { width: 3px; height: 32px }
            #explorer-resize::after { width: 32px; height: 3px }
            #explorer[data-sized] > section:first-child:not([data-detached]) { display: flex; flex-direction: column; flex: 0 0 var(--explorer-height) }
            #explorer[data-sized] #exam-tree { min-height: 0; max-height: none; flex: 1 1 auto }
            #explorer { display: flex; flex-direction: column; gap: 8px; min-height: 0 }
            #explorer > section:first-child { flex: 3 0 auto; min-height: 195px }
            #explorer-details { flex: 2 0 auto; min-height: 145px }
            .workspace-card { border: 1px solid #e2ddeb; border-radius: 12px; background: white; overflow: hidden }
            .panel-heading { margin: 0; padding: 12px 14px; background: #e9e1f9 }
            .pane-header { display: flex; align-items: center; justify-content: space-between; gap: 4px; background: #e9e1f9 }
            .pane-header .panel-heading { min-width: 0; padding-right: 0 }
            #workspace[data-no-docked] { grid-template-columns: minmax(0, 1fr) }
            #workspace[data-no-docked] > :is(#explorer, #sidebar-resize) { display: none }
            #workspace > #explorer .pane-header, .bar-grip { cursor: grab; touch-action: none; user-select: none }
            .bar-grip { padding: 2px 5px; opacity: .75 }
            [data-detached].menu-bar, [data-detached].toolbar, [data-detached].format-toolbar { display: none }
            #pane-dock-target { position: fixed; z-index: 30; pointer-events: none; box-sizing: border-box;
              border: 2px dashed #6450a8; background: #e9e1f975; border-radius: 6px }
            #pane-dock-target[data-hot] { border-style: solid; background: #d6c8f4a0 }
            #explorer[data-one-docked] #explorer-resize { display: none }
            #explorer[data-one-docked] > .workspace-card:not([data-detached]) { flex: 1 0 auto }
            #explorer > .workspace-card[data-detached] { display: none }
            @media (max-width: 700px) {
              #workspace[data-no-docked] { grid-template-columns: minmax(0,1fr) }
              #workspace[data-no-docked] #explorer { height: 0 }
            }

            #exam-tree { max-height: 45vh; overflow: auto; padding: 8px 8px 10px }
            #exam-root-row, #practice-set-tree { box-sizing: border-box; width: max-content; min-width: 100% }
            #exam-root-row:not([hidden]) { display: flex; align-items: stretch; gap: 4px }
            #exam-root { flex: 1; text-align: left; font-weight: 700; white-space: nowrap }
            #toggle-exam-tree { padding: 0 8px }
            #exam-root[aria-current="true"] { background: #e4d9fa; border-color: #b7afc6 }
            #practice-set-tree { padding-left: 12px }
            #practice-set-tree > details { position: relative; padding-left: 13px }
            #exam-tree summary, .tree-question { position: relative; white-space: nowrap; line-height: 18px }
            #exam-tree summary { cursor: pointer; padding: 2px 5px; border-radius: 6px }
            #practice-set-tree > details::before, .tree-question::before {
              content: ""; position: absolute; left: 0; top: 0; bottom: 0; border-left: 1px dotted #8a819c }
            #practice-set-tree > details:last-child::before, .tree-question:last-child::before {
              bottom: auto; height: 11px }
            #exam-tree summary::before, .tree-question::after {
              content: ""; position: absolute; left: -13px; top: 11px; width: 13px; border-top: 1px dotted #8a819c }
            .tree-question::after { left: 0 }
            .tree-question[draggable="true"] { cursor: grab }
            .tree-question[data-drop="before"] { box-shadow: inset 0 2px #007b70 }
            .tree-question[data-drop="after"] { box-shadow: inset 0 -2px #007b70 }
            #explorer-menu { position: fixed; z-index: 4; min-width: 166px; padding: 5px;
              border: 1px solid #b7afc6; border-radius: 8px; background: white; box-shadow: 0 5px 14px #2b196f30 }
            #explorer-menu button { display: block; width: 100%; border: 0; text-align: left }
            #explorer-menu button[hidden],
            body:has(#explorer > section:first-child[data-detached]) #explorer-menu { display: none }
            #exam-tree summary[aria-current="true"] { background: #e4d9fa; font-weight: 700 }
            .tree-question { display: block; width: 100%; text-align: left; background: transparent; border: 0; padding: 2px 5px 2px 17px; margin: 0 }
            .tree-question[hidden] { display: none }
            .tree-question[aria-current] { background: #e4d9fa; color: #1b1051; font-weight: 700 }

            #explorer-details dl { padding: 0 14px }
            #explorer-details dt { color: #505970; font-size: 14px }
            #explorer-details dd { margin: 0 0 10px; font-weight: 600; overflow-wrap: anywhere }
            #question-summary:not([hidden]) { display: grid; grid-template-columns: minmax(0, 44%) minmax(0, 1fr);
              align-items: start; column-gap: 7px; margin: 7px 0 0 }
            #question-summary dt, #question-summary dd { margin: 0; padding: 6px 0;
              font-size: 13px; border-bottom: 1px solid #eeeaf4; overflow-wrap: anywhere }
            #question-summary select { width: 100%; min-width: 0; padding: 3px 5px; font-size: inherit }
            #choice-properties { padding: 0 14px 12px; font-size: 13px }
            #choice-properties > label { display: grid; grid-template-columns: minmax(0,44%) minmax(0,1fr);
              align-items: center; column-gap: 7px; padding: 4px 0; border-bottom: 1px solid #eeeaf4; overflow-wrap: anywhere }
            #choice-properties > label input:not([type="checkbox"]), #choice-properties > label select {
              width: 100%; min-width: 0; padding: 3px 5px; font-size: inherit }
            #choice-properties > label input[type="checkbox"] { order: 1; justify-self: start; margin: 3px 0 }
            #choice-properties details { margin-top: 8px }
            #assign-objectives { margin-bottom: 8px }
            #objective-options { max-height: 200px; overflow: auto }
            #objective-options label { display: flex; gap: 6px; margin: 6px 0 }
            #exam-content { display: flex; flex-direction: column; min-width: 0; min-height: 0 }
            #exam-view-scroll { flex: 1 1 auto; min-height: 0; padding: 16px }
            @media (min-width: 701px) {
              body:has(> #workspace) { height: 100dvh; overflow: hidden }
              #exam-view-scroll, #workspace > #explorer { overflow: auto }
            }
            #exam-views { margin-bottom: 12px; display: flex; flex-wrap: wrap; gap: 6px }
            #exam-views[hidden] { display: none }
            #exam-views button[aria-pressed="true"] { background: #38268d; color: white }
            #case-view label { display: grid; gap: 5px; margin: 10px 0 }
            #case-scenario { min-height: 160px; resize: vertical; padding: 8px; font: inherit }
            #case-exhibits { padding: 0; list-style: none }
            #case-exhibits li { display: flex; align-items: center; justify-content: space-between; gap: 8px; margin: 6px 0 }
            #exam-properties label { display: grid; gap: 5px; margin: 10px 0 }
            #exam-properties label:has(input[type="checkbox"]) { display: flex; align-items: center }
            #exam-properties textarea { min-height: 100px; resize: vertical; padding: 8px; font: inherit }
            #exam-sections table { width: 100%; border-collapse: collapse; margin-top: 12px }
            #catalog-dialog { width: min(850px, 94vw); max-height: 90vh; color: inherit; border: 1px solid #e2ddeb; border-radius: 12px }
            #catalog-dialog::backdrop { background: #242a3d80 }
            #catalog-dialog h2 { margin-top: 0 }
            #catalog-layout { display: grid; grid-template-columns: minmax(0, 1fr) minmax(0, .8fr); gap: 14px }
            #catalog-tree { max-height: 52vh; overflow: auto; border: 1px solid #e2ddeb; border-radius: 9px; padding: 8px }
            #catalog-tree button { display: block; text-align: left; width: 100%; border: 0; overflow-wrap: anywhere }
            #catalog-tree button[aria-current] { background: #e4d9fa; font-weight: 700 }
            #catalog-tree .objective-row { padding-left: 24px }
            #catalog-fields label { display: grid; gap: 5px; margin-bottom: 8px }
            #catalog-fields input, #catalog-fields textarea { width: 100%; min-width: 0; font: inherit }
            #catalog-fields textarea { min-height: 72px }
            .catalog-actions { display: flex; flex-wrap: wrap; gap: 6px; margin-top: 8px }
            #save-catalog { background: #38268d; border-color: #38268d; color: white }
            @media (max-width: 620px) { #catalog-layout { grid-template-columns: minmax(0, 1fr) } #catalog-tree { max-height: 26vh } }
            #exam-sections th, #exam-sections td { text-align: left; padding: 8px; border-bottom: 1px solid #e2ddeb }
            #exam-sections th { background: #e9e1f9 }
            @media (max-width: 700px) {
              #workspace { grid-template-columns: minmax(0,1fr) }
              #sidebar-resize { display: none }
              #exam-tree { max-height: 25vh }
              #exam-content { grid-row: 1; min-height: 360px }
              #explorer > section:first-child, #explorer-details { min-height: 0 }
            }
            #link-dialog { width: min(420px, 92vw); border: 1px solid #b5bdd0; border-radius: 8px; color: inherit }
            #link-dialog::backdrop { background: #242a3d80 }
            #link-dialog h2 { margin-top: 0 }
            #link-dialog label { display: grid; gap: 4px; margin-bottom: 12px }
            #link-dialog input { min-width: 0; cursor: text }
            #link-error { color: #8b2432; min-height: 1.4em }
          </style>
        </head>
        <body>
          <nav id="application-menu" class="menu-bar" aria-label="Application menu">
            <span class="bar-grip" title="Drag to undock the menu bar" aria-hidden="true">⠿</span>
            <details><summary>File</summary><div class="menu-items">
              <button type="button" id="new-window">New Window</button>
              <button type="button" id="new-exam" aria-keyshortcuts="Control+N">New Exam <kbd>Ctrl+N</kbd></button>
              <button type="button" data-action="open-exam" aria-keyshortcuts="Control+O">Open Exam… <kbd>Ctrl+O</kbd></button>
              <button type="button" id="close-exam" aria-keyshortcuts="Control+W" disabled>Close Exam <kbd>Ctrl+W</kbd></button>
              <button type="button" data-action="save-exam" aria-keyshortcuts="Control+S" disabled>Save <kbd>Ctrl+S</kbd></button>
              <button type="button" id="save-exam-as" aria-keyshortcuts="Control+Shift+S" disabled>Save As… <kbd>Ctrl+Shift+S</kbd></button>
              <hr>
              <button type="button" data-action="print-exam" aria-keyshortcuts="Control+P" disabled>Print / Export PDF… <kbd>Ctrl+P</kbd></button>
              <hr>
              <button type="button" id="autosave-settings">Auto Save Settings…</button>
              <button type="button" id="import-pbqs" disabled>Import PBQs from Exam...</button>
              <button type="button" id="open-recovery">Open Recovery Copy…</button>
              <hr>
              <button id="open" type="button">Open HTML…</button>
              <button id="save" type="button" disabled>Save HTML…</button>
              <hr>
              <div id="recent-exams" aria-label="Recent Exams">
                <div class="recent-heading">Recent Exams</div>
                <button type="button" disabled>No recent exams</button>
              </div>
              <hr>
              <button type="button" id="exit-application">Exit</button>
            </div></details>
            <details><summary>View</summary><div class="menu-items">
              <button type="button" data-action="preview" disabled>Student Preview</button>
              <button type="button" id="float-menu">Undock Menu Bar</button>
              <button type="button" id="float-toolbar">Undock Toolbar</button>
              <button type="button" id="float-formatting" disabled>Undock Formatting Toolbar</button>
              <button type="button" id="reset-pane-layout" aria-keyshortcuts="Control+Shift+L">Set Default Layout <kbd>Ctrl+Shift+L</kbd></button>
            </div></details>
            <details><summary>Exam</summary><div class="menu-items">
              <button type="button" data-exam-view="exam-properties" disabled>Properties</button>
              <button type="button" data-exam-view="exam-sections" disabled>Sections and Objectives</button>
            </div></details>
            <details><summary>Question</summary><div class="menu-items">
              <button type="button" id="add-question" disabled>Add Question</button>
              <button type="button" data-exam-view="question-view" disabled>Current Question</button>
              <button type="button" data-organize="copy" disabled>Copy Question</button>
              <button type="button" data-organize="paste" disabled>Paste Question</button>
              <button type="button" data-organize="delete-question" disabled>Delete Question…</button>
            </div></details>
          </nav>
          <div id="exam-toolbar" class="toolbar" aria-label="Exam actions">
            <span class="bar-grip" title="Drag to undock the toolbar" aria-hidden="true">⠿</span>
            <div class="toolbar-group" role="group" aria-label="Exam files">
              <button id="open-exam" class="toolbar-icon" type="button" title="Open Exam" aria-label="Open Exam">
                <svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-linejoin="round" aria-hidden="true">
                  <path d="M2 15.5V4.5h5l2 2h7v2M2 15.5h13.5l2.5-7H5z"/>
                </svg>
              </button>
              <button id="save-exam" class="toolbar-icon" type="button" title="Save exam" aria-label="Save exam" disabled>
                <svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-linejoin="round" aria-hidden="true">
                  <path d="M4 2.5h9l2.5 2.5v12.5H4zM6.5 2.5v5h6v-5M6.5 17.5v-6H13v6"/>
                </svg>
              </button>
              <button id="print-exam" class="toolbar-icon" type="button" title="Print / Export PDF" aria-label="Print / Export PDF" disabled>
                <svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-linejoin="round" aria-hidden="true">
                  <path d="M5.5 7V2.5h9V7M5.5 15H2.5V7h15v8h-3M5.5 12h9v5.5h-9zM14 9.5h1.5"/>
                </svg>
              </button>
            </div>
            <div class="toolbar-group" role="group" aria-label="Authoring">
              <button id="add-case-study" type="button" disabled>+ Case Study</button>
            </div>
          </div>
          <main id="workspace">
            <aside id="explorer">
              <section class="workspace-card">
                <div class="pane-header">
                  <h2 class="panel-heading">Exam Explorer</h2>
                </div>
                <div class="explorer-actions">
                  <button type="button" class="explorer-icon" id="add-practice-set" title="Add Practice Set" aria-label="Add Practice Set" disabled>
                    <svg viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                      <path d="M1.5 13V3.5h4l2 2h6.8V13zM6 9.2h4.8M8.4 6.8v4.8"/>
                    </svg>
                  </button>
                  <button type="button" class="explorer-icon" data-action="add-question" title="Add Question" aria-label="Add Question" disabled>
                    <svg viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                      <path d="M3.5 1.5h6l3 3v10h-9zM9.5 1.5v3h3M5.7 9.5h4.6M8 7.2v4.6"/>
                    </svg>
                  </button>
                  <button type="button" class="explorer-icon" data-organize="up" title="Move question up" aria-label="Move question up" disabled>↑</button>
                  <button type="button" class="explorer-icon" data-organize="down" title="Move question down" aria-label="Move question down" disabled>↓</button>
                </div>
                <div class="explorer-find">
                  <input id="explorer-search" type="search" placeholder="Find a question" aria-label="Find a question by name or number" disabled>
                  <button id="find-next" type="button" disabled>Find next</button>
                </div>
                <div id="exam-tree">
                  <div id="exam-root-row" hidden>
                    <button type="button" id="toggle-exam-tree" aria-controls="practice-set-tree" aria-expanded="true" aria-label="Collapse practice sets">▾</button>
                    <button type="button" id="exam-root"></button>
                  </div>
                  <div id="practice-set-tree"></div>
                </div>
              </section>
              <button type="button" id="explorer-resize" aria-label="Resize Exam Explorer height"></button>
              <section id="explorer-details" class="workspace-card">
                <div class="pane-header">
                  <h2 class="panel-heading">Properties</h2>
                </div>
                <dl id="exam-summary" hidden>
                  <dt>Type</dt><dd id="summary-exam-type">Standard Exam</dd>
                  <dt>Exam name</dt><dd id="summary-exam-name"></dd>
                  <dt>Questions</dt><dd id="summary-question-count"></dd>
                  <dt>Exam objectives</dt><dd id="summary-objective-count"></dd>
                  <dt><label for="summary-exam-template">Reporting Template</label></dt>
                  <dd><select id="summary-exam-template"></select></dd>
                </dl>
                <dl id="question-summary" hidden>
                  <dt>Question</dt><dd id="summary-question-name"></dd>
                  <dt id="summary-answer-type-label">Answer type</dt><dd id="summary-answer-type"></dd>
                  <dt>Practice set</dt><dd id="summary-practice-set"></dd>
                  <dt>Exam objectives</dt><dd id="summary-question-objectives"></dd>
                  <dt>Context</dt><dd id="summary-question-context"></dd>
                  <dt><label for="question-case-study">Case Study</label></dt>
                  <dd><select id="question-case-study"></select></dd>
                </dl>
                <div id="choice-properties" hidden>
                  <label>Answer type
                    <select id="question-answer-type">
                      <option value="single">Single Select</option>
                      <option value="multiple">Multiple Select</option>
                    </select>
                  </label>
                  <label title="Randomize choice order for each new Student Simulator attempt.">
                    <input id="question-shuffle" type="checkbox"> Allow Shuffle Choices
                  </label>
                  <label>Complexity (1–10) <input id="question-complexity" type="number" min="1" max="10" step="1" required></label>
                  <label>Last choice letter <input id="last-choice-letter" maxlength="1"></label>
                  <label>Number of choices <select id="question-choice-count"></select></label>
                  <details id="assign-objectives">
                    <summary>Assign exam objectives…</summary>
                    <div id="objective-options"></div>
                  </details>
                  <button type="button" id="manage-question-catalog">Manage sections and objectives…</button>
                </div>
              </section>
            </aside>
            <button type="button" id="sidebar-resize" aria-label="Resize sidebar width"></button>
            <section id="exam-content" class="workspace-card">
              <div id="exam-view-scroll">
              <section id="welcome" aria-labelledby="welcome-title">
                <div>
                  <h1 id="welcome-title">CertExam Studio</h1>
                  <p>Create or open an exam to begin authoring.</p>
                  <button type="button" id="welcome-new" data-action="new-exam">+ Create Standard Exam</button>
                </div>
              </section>
              <nav id="exam-views" aria-label="Exam views" hidden>
                <button type="button" data-view="question-view">Question</button>
                <button type="button" data-view="exam-properties">Properties</button>
                <button type="button" data-view="exam-sections">Sections</button>
              </nav>
              <section id="case-view" hidden>
                <h2>Case Study</h2>
                <label>Title <input id="case-title"></label>
                <label>Scenario <textarea id="case-scenario"></textarea></label>
                <button type="button" id="add-case-question">+ Add Question</button>
                <button type="button" id="delete-case-study">Delete Case Study…</button>
                <h2>Exhibits</h2>
                <button type="button" id="attach-case-exhibit">Attach Exhibit…</button>
                <ul id="case-exhibits"></ul>
              </section>
              <section id="exam-properties" hidden>
                <h2>Exam Properties</h2>
                <label>Exam name <input data-property="Name"></label>
                <label>Exam template
                  <select id="exam-template" data-property="ExamTemplate">
                    <option value="automatic" selected>Automatic</option>
                    <option value="general">General certification</option>
                    <option value="comptia">CompTIA</option>
                    <option value="microsoft">Microsoft</option>
                  </select>
                </label>
                <label>Title <input data-property="Title"></label>
                <label>Exam number <input data-property="Number"></label>
                <label>File version <input data-property="Version"></label>
                <label>Passing score <input data-property="PassingScore" type="number" min="1" max="1000"></label>
                <label>Time limit (minutes) <input data-property="TimeLimit" type="number" min="1" max="1440"></label>
                <label><input data-property="ShowDescription" type="checkbox"> Show description before the exam</label>
                <label>Description <textarea data-property="Description"></textarea></label>
              </section>
              <section id="exam-sections" hidden>
                <h2>Sections</h2>
                <button type="button" id="manage-catalog">Manage sections and objectives…</button>
                <table><thead><tr><th scope="col">Name</th><th scope="col">Questions</th></tr></thead><tbody></tbody></table>
              </section>
              <section id="question-view" role="tabpanel" aria-labelledby="edit-question-tab" hidden>
                <div id="student-question-preview" hidden></div>
                <div id="question-authoring">
            <form id="exam-navigation" hidden>
              <strong id="exam-title"></strong>
              <label for="exam-number">Question</label>
              <input id="exam-number" type="number" min="1" step="1" required>
              <span id="exam-count"></span>
              <button type="submit">Go</button>
            </form>
            <div id="format-toolbar" class="format-toolbar" aria-label="Formatting Toolbar">
            <span class="bar-grip" title="Drag to undock the formatting toolbar" aria-hidden="true">⠿</span>
            <div class="format-group" role="group" aria-label="Font and size">
              <select data-format="fontName" aria-label="Font family" title="Font family">
                <option value="">Choose font</option>
                <option value="sans-serif">Sans serif</option>
                <option value="serif">Serif</option>
                <option value="monospace">Monospace</option>
                <option value="Arial, sans-serif">Arial</option>
                <option value="Georgia, serif">Georgia</option>
                <option value="Consolas, monospace">Consolas</option>
              </select>
              <input type="text" inputmode="decimal" list="font-size-presets" data-format="fontSize" aria-label="Font size in points"
                     title="Font size in points. Press Enter to apply.">
              <datalist id="font-size-presets">
                <option value="7.5"></option><option value="9.75"></option><option value="10"></option><option value="11"></option><option value="12"></option>
                <option value="13.5"></option><option value="14"></option><option value="18"></option><option value="24"></option><option value="36"></option>
              </datalist>
            </div>
            <div class="format-group" role="group" aria-label="Text formatting">
              <button type="button" class="format-icon" data-command="bold" aria-label="Bold" title="Bold" aria-pressed="false"><b>B</b></button>
              <button type="button" class="format-icon" data-command="italic" aria-label="Italic" title="Italic" aria-pressed="false"><i>I</i></button>
              <button type="button" class="format-icon" data-command="underline" aria-label="Underline" title="Underline" aria-pressed="false"><u>U</u></button>
              <input type="color" data-format="foreColor" aria-label="Text color" title="Text color" value="#242a3d">
              <span id="color-state" aria-live="polite"></span>
            </div>
            <div class="format-group" role="group" aria-label="Paragraph formatting">
              <button type="button" class="format-icon" data-command="justifyLeft" aria-label="Align left" title="Align left" aria-pressed="false"><span class="paragraph-lines" aria-hidden="true"><i></i><i></i><i></i><i></i></span></button>
              <button type="button" class="format-icon" data-command="justifyCenter" aria-label="Center" title="Center" aria-pressed="false"><span class="paragraph-lines" aria-hidden="true"><i></i><i></i><i></i><i></i></span></button>
              <button type="button" class="format-icon" data-command="justifyRight" aria-label="Align right" title="Align right" aria-pressed="false"><span class="paragraph-lines" aria-hidden="true"><i></i><i></i><i></i><i></i></span></button>
              <button type="button" class="format-icon" data-command="insertUnorderedList" aria-label="Bulleted list" title="Bulleted list" aria-pressed="false">•☰</button>
              <button type="button" class="format-icon" data-command="insertOrderedList" aria-label="Numbered list" title="Numbered list" aria-pressed="false">¹☰</button>
              <select data-format="lineSpacing" aria-label="Line spacing" title="Line spacing">
                <option value="" selected disabled>Line spacing</option>
                <option value="1">1.0 (Single)</option>
                <option value="1.15">1.15</option>
                <option value="1.5">1.5</option>
                <option value="2">2.0 (Double)</option>
              </select>
            </div>
            <div class="format-group" role="group" aria-label="Links">
              <button type="button" class="format-icon" id="insert-link" title="Insert or edit link (Ctrl+K)" aria-label="Insert or edit link" aria-keyshortcuts="Control+K Meta+K">
                <span aria-hidden="true">🔗</span>
              </button>
            </div>
            </div>
            <p id="instructions">Type or paste formatted content, including editable Word tables, into either section.</p>
            <h2 id="question-heading">Question</h2>
            <div class="editor-frame">
              <div id="document" class="editor" contenteditable="true" role="textbox" aria-multiline="true"
                aria-labelledby="question-heading" aria-describedby="instructions"></div>
              <button type="button" class="editor-resize-edge" aria-label="Resize Question height"></button>
            </div>
            <button id="edit-hotspot" type="button" hidden>Edit Hotspot...</button>
            <button id="edit-select-place" type="button" hidden>Edit Select and Place...</button>
            <section id="question-answers" hidden>
              <h2>Answer choices</h2>
              <p id="answer-instructions"></p>
              <div id="answer-options"></div>
              <button type="button" id="add-choice">+ Add choice</button>
            </section>
            <h2 id="explanation-heading">Explanation</h2>
            <div class="editor-frame">
              <div id="explanation" class="editor" contenteditable="true" role="textbox" aria-multiline="true"
                aria-labelledby="explanation-heading"></div>
              <button type="button" class="editor-resize-edge" aria-label="Resize Explanation height"></button>
            </div>
                </div>
              </section>
              </div>
              <div id="question-tabs" role="tablist" aria-label="Question editor views" hidden>
                <button type="button" id="edit-question-tab" role="tab" aria-selected="true" aria-controls="question-view">Question and Answer</button>
                <button type="button" id="preview" role="tab" aria-selected="false" aria-controls="question-view" tabindex="-1" disabled>Student Preview</button>
              </div>
            </section>
          </main>
          <dialog id="hotspot-dialog" aria-labelledby="hotspot-editor-heading">
            <form id="hotspot-form">
              <h2 id="hotspot-editor-heading" tabindex="-1" autofocus>Edit Hotspot</h2>
              <div id="placement-tabs" role="tablist" aria-label="Select and Place designer" hidden>
                <button type="button" id="placement-design" role="tab" aria-selected="true" aria-controls="answer-area-layout">Question Design</button>
                <button type="button" id="placement-solution" role="tab" aria-selected="false" aria-controls="answer-area-layout">Solution</button>
              </div>
              <p id="answer-area-instructions"></p>
              <label>Background image <input id="hotspot-background" type="file" accept=".png,.jpg,.jpeg,.gif,.bmp"></label>
              <label id="placement-kind" hidden>Draw <select id="placement-tool">
                <option value="move">Select / Move</option><option value="image">Resize image</option><option value="source">Draw source (blue)</option><option value="target">Draw target (red)</option>
                <option value="assign" hidden>Assign by dragging</option>
              </select></label>
              <label><input id="hotspot-multiple" type="checkbox"> Allow multiple selections</label>
              <div id="placement-tools" hidden>
                <button type="button" id="placement-undo">Undo</button><button type="button" id="placement-redo">Redo</button>
                <button type="button" id="placement-delete">Delete selected</button>
                <button type="button" id="placement-out" aria-label="Zoom out">-</button>
                <button type="button" id="placement-in" aria-label="Zoom in">+</button>
                <button type="button" id="placement-actual">100%</button><button type="button" id="placement-fit">Fit</button>
                <output id="placement-scale"></output>
                <button type="button" id="placement-preview">Student Preview</button>
              </div>
              <div id="answer-area-layout">
                <div id="answer-area-scroller"><div id="hotspot-editor-board" aria-label="Answer-area image"></div></div>
                <div>
                  <ol id="hotspot-region-list" aria-label="Answer-area regions"></ol>
                  <div id="placement-size" hidden>
                    <label>Width <input id="placement-width" type="number" min="3" step="any" aria-label="Canvas width"></label>
                    <label>Height <input id="placement-height" type="number" min="3" step="any" aria-label="Canvas height"></label>
                    <button type="button" id="placement-resize">Resize canvas</button>
                  </div>
                </div>
              </div>
              <p id="hotspot-editor-error" role="alert" hidden></p>
              <button type="submit">Apply</button>
              <button id="cancel-hotspot" type="button">Cancel</button>
            </form>
          </dialog>
          <dialog id="designer-candidate" aria-labelledby="designer-candidate-title">
            <h2 id="designer-candidate-title">Candidate Response</h2>
            <div id="designer-candidate-content"></div>
            <form method="dialog"><button>Close Preview</button></form>
          </dialog>
          <dialog id="close-draft-dialog" aria-labelledby="close-draft-title">
            <form method="dialog">
              <h2 id="close-draft-title">Save changes?</h2>
              <p>Save your changes before closing?</p>
              <button value="save">Save</button>
              <button value="discard">Don't Save</button>
              <button value="cancel" autofocus>Cancel</button>
            </form>
          </dialog>
          <footer class="status-bar" aria-label="Workspace status">
            <span id="status" role="status">Ready</span><span id="status-question-count">Questions: 0</span><span>CertExam Studio</span>
          </footer>
          <template id="student-question-template">
            <style>:host{display:block;font:16px system-ui,sans-serif;color:#17213b;background:#fff;margin:12px;overflow-wrap:anywhere}p{margin:0 0 .55em}span,p{white-space:pre-wrap}table{border-collapse:collapse;max-width:100%}td{vertical-align:top;padding:.2em .45em}img{max-width:100%;height:auto;vertical-align:middle}img[height]{object-fit:contain}ol,ul{margin-top:.2em}header{margin:-12px -12px 0;padding:16px 24px;background:#2f266e;color:white}header strong{font-size:26px}main{padding:4px 12px 24px}h1{font-size:26px;margin-bottom:6px}fieldset{border:0;padding:12px 0;margin:0}legend{font-weight:600}.choice{display:flex;align-items:flex-start;padding:5px 0}.choice input{margin:4px 10px 0 0}.choice section,.choice p{display:inline;margin:0}.training-score{font-weight:700;color:#2f266e}.choice.correct{color:#176339;background:#eef8f0}.choice.incorrect{color:#9a2c29;background:#fff0ee}.answer-panel{margin-top:18px;padding:16px;border:1px solid #e3d9ad;background:#fff9e1}.answer-panel h2{margin:0 0 10px;font-size:20px}.answer-panel .explanation{white-space:pre-wrap}
              main{padding-top:16px}
              .exam-title[hidden]{display:none}
              .hotspot-board{position:relative;max-width:100%;background:#fff;border:1px solid #d8d4e4;margin-top:8px;box-sizing:border-box}
              .hotspot-board img{display:block;width:100%;height:100%;object-fit:fill}
              .hotspot-region{position:absolute;padding:0;border:2px solid transparent;border-radius:3px;background:transparent;cursor:pointer}
              .hotspot-region:hover,.hotspot-region:focus-visible{border-color:#554492}
              .hotspot-region[aria-pressed=true]{border-color:#3266b4;background:#3266b440}
              .hotspot-region.correct{border-color:#176339;background:#17633935}
              .hotspot-region.incorrect{border-color:#b83b42;background:#b83b4235}
              .placement-source,.placement-target{overflow:hidden;touch-action:manipulation}
              .placement-source{cursor:grab}
              .placement-target{border:2px dashed #665986}
              .placement-target.drop-ready{background:#3266b440;border-color:#3266b4}
              .placement-crop{position:absolute;inset:0;overflow:hidden;pointer-events:none}
              .placement-crop img{position:absolute;max-width:none}
              .candidate-response{width:min(1000px,86vw);max-height:85vh;border:1px solid #665986;border-radius:8px;color:inherit}
              .candidate-response::backdrop{background:#242a3d80}
              .candidate-response h2{margin-top:0}
              .candidate-response footer{display:flex;justify-content:flex-end;gap:8px}
              .preview-actions{display:flex;gap:12px;align-items:center;margin-top:12px}
              .preview-actions button{font:inherit;padding:6px 12px}
              .answer-panel[hidden], fieldset[hidden], .preview-actions[hidden]{display:none}
            </style>
            <header><strong>CertExam Studio</strong><br>Student Edition</header>
            <main>
              <p class="exam-title"></p>
              <div class="stem"></div>
              <fieldset><legend>Select an answer</legend></fieldset>
              <div class="preview-actions">
                <label><input type="checkbox"> Flag for review</label>
                <button type="button">Show answer</button>
              </div>
              <section class="answer-panel" hidden>
                <h2>Answer and explanation</h2>
                <p><strong>Your answer</strong> <span class="selected"></span></p>
                <p><strong>Correct answer</strong> <span class="correct-letters"></span></p>
                <div class="explanation"></div>
              </section>
            </main>
          </template>
          <div id="explorer-menu" role="group" aria-label="Explorer actions" hidden>
            <button type="button" data-context="copy">Copy Question</button>
            <button type="button" data-context="paste">Paste Question</button>
            <button type="button" data-context="up">Move Up</button>
            <button type="button" data-context="down">Move Down</button>
            <button type="button" data-context="delete-question">Delete Question…</button>
            <button type="button" data-context="copy-set">Copy Practice Set</button>
            <button type="button" data-context="paste-set">Paste Practice Set</button>
            <button type="button" data-context="delete-set">Delete Practice Set…</button>
            <button type="button" data-context="delete-case">Delete Case Study…</button>
            <button type="button" data-context="properties">Properties</button>
          </div>
          <div id="image-selection" hidden aria-hidden="true">
            <span class="image-resize-handle" data-corner="nw"></span>
            <span class="image-resize-handle" data-corner="ne"></span>
            <span class="image-resize-handle" data-corner="sw"></span>
            <span class="image-resize-handle" data-corner="se"></span>
            <div id="crop-layer" hidden>
              <div id="crop-region">
                <span class="image-resize-handle" data-corner="nw"></span>
                <span class="image-resize-handle" data-corner="ne"></span>
                <span class="image-resize-handle" data-corner="sw"></span>
                <span class="image-resize-handle" data-corner="se"></span>
              </div>
            </div>
          </div>
          <div id="image-menu" aria-label="Editor context menu" hidden>
            <button type="button" data-edit="cut">Cut</button>
            <button type="button" data-edit="copy">Copy</button>
            <button type="button" data-edit="paste">Paste</button>
            <button type="button" data-edit="paste-plain">Paste as plain text</button>
            <button type="button" data-edit="delete">Delete</button>
            <button type="button" data-edit="selectAll">Select all</button>
            <hr>
            <button type="button" id="open-font-menu" aria-expanded="false" aria-controls="font-menu">Font</button>
            <div id="font-menu" class="menu-section" hidden>
              <button type="button" data-menu-format="bold">Bold</button>
              <button type="button" data-menu-format="italic">Italic</button>
              <button type="button" data-menu-format="underline">Underline</button>
              <label>Family <select data-menu-format="fontName" aria-label="Font family"></select></label>
              <label>Size <input type="text" inputmode="decimal" data-menu-format="fontSize" aria-label="Font size in points"></label>
              <label>Text color <input type="color" data-menu-format="foreColor"></label>
            </div>
            <button type="button" id="open-image-menu" data-mnemonic="i" aria-keyshortcuts="Alt+I" aria-expanded="false" aria-controls="image-actions"><span><u>I</u>mage</span></button>
            <div id="image-actions" class="menu-section" hidden>
              <button type="button" id="context-crop" data-mnemonic="c" aria-keyshortcuts="Alt+C Control+Alt+C Meta+Alt+C"><u>C</u>rop image</button>
              <button type="button" id="undo-crop" data-mnemonic="u" aria-keyshortcuts="Alt+U Control+Alt+Z Meta+Alt+Z"><u>U</u>ndo crop</button>
              <button type="button" id="redo-crop" data-mnemonic="r" aria-keyshortcuts="Alt+R Control+Alt+Y Meta+Alt+Y"><u>R</u>edo crop</button>
              <button type="button" id="apply-crop" data-mnemonic="a" aria-keyshortcuts="Alt+A Enter" title="Alt+A or Enter" hidden><u>A</u>pply crop</button>
              <button type="button" id="cancel-crop" data-mnemonic="c" aria-keyshortcuts="Alt+C Escape" title="Alt+C or Esc" hidden><u>C</u>ancel crop</button>
            </div>
          </div>
          <dialog id="link-dialog" aria-labelledby="link-heading">
            <h2 id="link-heading">Insert link</h2>
            <form id="link-form">
              <label>Display text <input id="link-text" type="text"></label>
              <label>Web address <input id="link-url" type="text" inputmode="url" placeholder="https://example.com" required></label>
              <p id="link-error" role="status"></p>
              <button type="button" id="cancel-link">Cancel</button>
              <button type="submit">Apply link</button>
            </form>
          </dialog>
          <dialog id="question-type-dialog" aria-labelledby="question-type-heading">
            <h2 id="question-type-heading">Choose a question type</h2>
            <form id="question-type-form">
              <label><input type="radio" name="question-type" value="single" checked> Multiple Choice (Single Select)</label>
              <label><input type="radio" name="question-type" value="multiple"> Multiple Choice (Multiple Select)</label>
              <label><input type="radio" name="question-type" value="hotspot"> Hotspot</label>
              <label><input type="radio" name="question-type" value="select-place"> Select and Place (Drag and Drop)</label>
              <button type="button" id="cancel-question-type">Cancel</button>
              <button type="submit" id="create-question">Create Question</button>
            </form>
          </dialog>
          <dialog id="catalog-dialog" aria-labelledby="catalog-heading">
            <h2 id="catalog-heading">Manage Exam Sections and Objectives</h2>
            <div id="catalog-layout">
              <div id="catalog-tree" aria-label="Sections and objectives"></div>
              <div id="catalog-fields">
                <label>Section / domain <input id="catalog-section"></label>
                <div class="catalog-actions">
                  <button type="button" id="add-section">Add section</button>
                  <button type="button" id="rename-section">Rename section</button>
                </div>
                <hr>
                <label>Objective code <input id="catalog-code" placeholder="1.2"></label>
                <label>Objective description <textarea id="catalog-description"></textarea></label>
                <div class="catalog-actions">
                  <button type="button" id="add-objective">Add objective</button>
                  <button type="button" id="update-objective">Update selected</button>
                  <button type="button" id="delete-objective">Delete selected</button>
                </div>
              </div>
            </div>
            <p id="catalog-status" role="status"></p>
            <div class="catalog-actions">
              <button type="button" id="save-catalog">Save catalog</button>
              <button type="button" id="cancel-catalog">Cancel</button>
            </div>
          </dialog>
          <dialog id="print-options-dialog" aria-labelledby="print-options-heading">
            <h2 id="print-options-heading">Print / Export PDF</h2>
            <form id="print-options-form">
              <fieldset><legend>Practice sets and case studies</legend><div id="print-sources"></div></fieldset>
              <label><input name="SelectedOnly" type="checkbox"> Current question only</label>
              <fieldset><legend>Output settings</legend>
                <label><input name="Properties" type="checkbox" checked> Exam file properties</label>
                <label><input name="Description" type="checkbox" checked> Description</label>
                <label><input name="Sections" type="checkbox" checked> Sections and objectives</label>
                <label><input name="Exhibits" type="checkbox" checked> Exhibits</label>
                <label><input name="Answers" type="checkbox"> Answers</label>
                <label><input name="Explanations" type="checkbox"> Explanations</label>
              </fieldset>
              <label>Footer <input name="Footer"></label>
              <button type="button" id="cancel-print-options">Cancel</button>
              <button type="submit">Open print preview</button>
            </form>
          </dialog>
          <dialog id="autosave-dialog" aria-labelledby="autosave-heading">
            <h2 id="autosave-heading">Auto Save</h2>
            <form id="autosave-form">
              <p><label><input type="checkbox" name="enabled"> Save an exam recovery copy automatically</label></p>
              <p><label>Interval (minutes) <input type="number" name="minutes" min="1" max="30" step="1" required></label></p>
              <button type="button" id="cancel-autosave">Cancel</button>
              <button type="submit">Save settings</button>
            </form>
          </dialog>
          <script>
            const editor = document.getElementById('document');
            const explanation = document.getElementById('explanation');
            const editors = [editor, explanation];
            const status = document.getElementById('status');
            const previewButton = document.getElementById('preview');
            const editQuestionTab = document.getElementById('edit-question-tab');
            const questionTabs = document.getElementById('question-tabs');
            const formatting = Array.from(document.querySelectorAll('[data-command]'));
            const formatFields = Array.from(document.querySelectorAll('[data-format]'));
            let focused = editor;
            let selectionRange = null;
            let formattingDetaching = false;
            let dirty = false;
            let preview = false;
            const imageSelection = document.getElementById('image-selection');
            let selectedImage = null;
            let resizeDrag = null;

            function positionImageSelection() {
              imageSelection.hidden = !selectedImage?.isConnected;
              if (imageSelection.hidden) return;
              const bounds = selectedImage.getBoundingClientRect();
              imageSelection.style.left = bounds.left + 'px';
              imageSelection.style.top = bounds.top + 'px';
              imageSelection.style.width = bounds.width + 'px';
              imageSelection.style.height = bounds.height + 'px';
            }

            const imageObserver = new ResizeObserver(positionImageSelection);
            const fieldObserver = new ResizeObserver(positionImageSelection);
            for (const field of editors) {
              fieldObserver.observe(field);
              const edge = field.nextElementSibling;
              let drag = null;
              const resizeField = height => {
                const minimum = parseFloat(getComputedStyle(field).minHeight);
                field.style.height = Math.max(minimum, height) + 'px';
              };
              edge.addEventListener('pointerdown', event => {
                if (event.button !== 0) return;
                event.preventDefault();
                drag = {pointerId: event.pointerId, y: event.clientY, height: field.offsetHeight};
                edge.setPointerCapture(event.pointerId);
              });
              edge.addEventListener('pointermove', event => {
                if (drag?.pointerId === event.pointerId) resizeField(drag.height + event.clientY - drag.y);
              });
              edge.addEventListener('lostpointercapture', () => { drag = null; });
              edge.addEventListener('keydown', event => {
                if (event.key !== 'ArrowUp' && event.key !== 'ArrowDown') return;
                event.preventDefault();
                resizeField(field.offsetHeight + (event.key === 'ArrowDown' ? 24 : -24));
              });
            }

            function selectImage(image) {
              if (image !== selectedImage) {
                imageMenu.hidden = true;
                finishCrop();
              }
              imageObserver.disconnect();
              selectedImage = image;
              if (image) {
                imageObserver.observe(image);
              }
              positionImageSelection();
            }

            function setImageWidth(width) {
              selectedImage.style.removeProperty('width');
              selectedImage.style.removeProperty('height');
              selectedImage.removeAttribute('height');
              selectedImage.width = width;
              dirty = true;
              positionImageSelection();
            }

            const cropLayer = document.getElementById('crop-layer');
            const cropRegion = document.getElementById('crop-region');
            const applyCrop = document.getElementById('apply-crop');
            const cancelCrop = document.getElementById('cancel-crop');
            const imageMenu = document.getElementById('image-menu');
            const contextCrop = document.getElementById('context-crop');
            const undoCrop = document.getElementById('undo-crop');
            const redoCrop = document.getElementById('redo-crop');
            const cropHistory = new WeakMap();
            const shortcutPrefix = /Mac/.test(navigator.platform) ? '⌘+Option+' : 'Ctrl+Alt+';
            contextCrop.title = 'Alt+C in menu, or ' + shortcutPrefix + 'C';
            undoCrop.title = 'Alt+U in menu, or ' + shortcutPrefix + 'Z';
            redoCrop.title = 'Alt+R in menu, or ' + shortcutPrefix + 'Y';
            let margins = null;

            function updateCropPreview() {
              cropRegion.style.inset = margins.map(value => value + '%').join(' ');
              applyCrop.disabled = margins.every(value => value === 0);
            }

            function finishCrop() {
              if (!margins) return;
              margins = null;
              imageMenu.hidden = true;
              cropDrag = null;
              cropLayer.hidden = true;
              imageSelection.removeAttribute('data-cropping');
            }

            function startCrop() {
              imageMenu.hidden = true;
              if (preview || !selectedImage?.naturalWidth) return;
              margins = [0, 0, 0, 0];
              imageSelection.setAttribute('data-cropping', '');
              cropLayer.hidden = false;
              updateCropPreview();
              positionImageSelection();
            }

            contextCrop.onclick = startCrop;
            function imageCropState(image) {
              return Object.fromEntries(['src', 'style', 'width', 'height'].map(name =>
                [name, image.getAttribute(name)]));
            }

            function stepCropHistory(redo) {
              if (preview || margins || !selectedImage?.isConnected) return false;
              const history = cropHistory.get(selectedImage);
              const from = redo ? history?.redo : history?.undo;
              const state = from?.pop();
              if (!state) return false;
              const to = redo ? history.undo : history.redo;
              to.push(imageCropState(selectedImage));
              imageMenu.hidden = true;
              for (const [name, value] of Object.entries(state)) {
                if (value === null) selectedImage.removeAttribute(name);
                else selectedImage.setAttribute(name, value);
              }
              selectImage(selectedImage);
              dirty = true;
              status.textContent = redo ? 'Crop redone.' : 'Crop undone.';
              return true;
            }
            undoCrop.onclick = () => stepCropHistory(false);
            redoCrop.onclick = () => stepCropHistory(true);
            cancelCrop.onclick = finishCrop;

            const fontMenu = document.getElementById('font-menu');
            const imageActions = document.getElementById('image-actions');
            const openFontMenu = document.getElementById('open-font-menu');
            const openImageMenu = document.getElementById('open-image-menu');
            const editActions = [...imageMenu.querySelectorAll('[data-edit]')];
            const fontActions = [...fontMenu.querySelectorAll('[data-menu-format]')];

            function setMenuSection(button, section, expanded) {
              button.setAttribute('aria-expanded', String(expanded));
              section.hidden = !expanded;
            }

            function fitEditorMenu(x = parseFloat(imageMenu.style.left), y = parseFloat(imageMenu.style.top)) {
              imageMenu.style.left = Math.max(0, Math.min(x, innerWidth - imageMenu.offsetWidth)) + 'px';
              imageMenu.style.top = Math.max(0, Math.min(y, innerHeight - imageMenu.offsetHeight)) + 'px';
            }

            const menuSections = [[openFontMenu, fontMenu], [openImageMenu, imageActions]];

            function positionMenuSection(button, section) {
              const menu = imageMenu.getBoundingClientRect();
              const row = button.getBoundingClientRect();
              const width = section.offsetWidth;
              const right = menu.right - 1;
              const left = menu.left - width + 1;
              const x = right + width <= innerWidth || left < 0 ? right : left;
              section.style.left = Math.max(0, Math.min(x, innerWidth - width)) + 'px';
              section.style.top = Math.max(0, Math.min(row.top, innerHeight - section.offsetHeight)) + 'px';
            }

            for (const [button, section] of menuSections) {
              const openSection = () => {
                if (button.disabled) return;
                for (const [otherButton, otherSection] of menuSections) {
                  setMenuSection(otherButton, otherSection, otherSection === section);
                }
                positionMenuSection(button, section);
              };
              button.onclick = openSection;
              button.addEventListener('pointerenter', openSection);
            }

            window.addEventListener('resize', () => {
              if (imageMenu.hidden) return;
              fitEditorMenu();
              for (const [button, section] of menuSections) {
                if (!section.hidden) positionMenuSection(button, section);
              }
            });
            imageMenu.addEventListener('scroll', () => {
              for (const [button, section] of menuSections) {
                if (!section.hidden) positionMenuSection(button, section);
              }
            });

            function prepareMenuSelection(field, event, image) {
              const selection = window.getSelection();
              const current = selection.rangeCount ? selection.getRangeAt(0) : null;
              const caret = document.caretRangeFromPoint?.(event.clientX, event.clientY);
              let range = current && field.contains(current.startContainer) && field.contains(current.endContainer)
                ? current.cloneRange() : null;
              if (image && !margins) {
                range = document.createRange();
                range.selectNode(image);
              } else if (!margins && caret && field.contains(caret.startContainer) &&
                  (!range || range.collapsed || !range.isPointInRange(caret.startContainer, caret.startOffset))) {
                range = caret;
              }

              focused = field;
              if (!range) {
                range = document.createRange();
                range.selectNodeContents(field);
                range.collapse(false);
              }
              selectionRange = range;
            }

            function restoreMenuSelection() {
              const range = selectionRange;
              focused.focus({preventScroll: true});
              const selection = window.getSelection();
              selection.removeAllRanges();
              if (range) selection.addRange(range);
            }

            for (const action of editActions) {
              action.onclick = () => {
                const command = action.dataset.edit;
                imageMenu.hidden = true;
                restoreMenuSelection();
                if (command === 'paste' || command === 'paste-plain') {
                  window.location.href = 'https://certexam.invalid/' + command;
                } else {
                  document.execCommand(command);
                }
              };
            }

            window.pasteEditorText = text => document.execCommand('insertText', false, text);
            window.pasteEditorHtml = (html, text) => {
              if (preview) return;
              restoreMenuSelection();
              if (!insertClipboardHtml(html) && text) window.pasteEditorText(text);
            };

            for (const control of fontActions) {
              const command = control.dataset.menuFormat;
              if (control.tagName === 'BUTTON') {
                control.onclick = () => {
                  imageMenu.hidden = true;
                  applyFormatting(command);
                };
              } else if (command === 'fontSize') {
                control.onkeydown = event => {
                  if (event.key !== 'Enter' || event.isComposing) return;
                  event.preventDefault();
                  imageMenu.hidden = true;
                  applyPointSize(control.value);
                };
              } else {
                control.onchange = () => {
                  if (!control.value) return;
                  imageMenu.hidden = true;
                  applyFormatting(command, control.value);
                };
              }
            }

            document.addEventListener('contextmenu', event => {
              const image = imageSelection.contains(event.target) ? selectedImage : event.target.closest('.editor img');
              const field = image?.closest('.editor') || event.target.closest('.editor');
              if (preview || !field) return;
              event.preventDefault();
              selectImage(image?.naturalWidth ? image : null);
              prepareMenuSelection(field, event, image);

              const cropping = margins !== null;
              contextCrop.hidden = undoCrop.hidden = redoCrop.hidden = cropping;
              applyCrop.hidden = cancelCrop.hidden = !cropping;
              const history = cropHistory.get(image);
              undoCrop.disabled = !history?.undo.length;
              redoCrop.disabled = !history?.redo.length;
              openImageMenu.disabled = !selectedImage;
              openFontMenu.disabled = cropping;
              for (const action of editActions) {
                action.disabled = cropping || (['cut', 'copy', 'delete'].includes(action.dataset.edit) && selectionRange.collapsed);
              }
              setMenuSection(openFontMenu, fontMenu, false);
              setMenuSection(openImageMenu, imageActions, cropping);
              updateToolbar(selectionRange);
              for (const control of fontActions) {
                if (control.tagName === 'BUTTON') continue;
                const toolbarControl = document.querySelector('[data-format="' + control.dataset.menuFormat + '"]');
                if (control.tagName === 'SELECT') {
                  control.replaceChildren(...Array.from(toolbarControl.options, option => option.cloneNode(true)));
                  control.selectedIndex = toolbarControl.selectedIndex;
                } else {
                  control.value = toolbarControl.value;
                }
              }
              imageMenu.hidden = false;
              fitEditorMenu(event.clientX, event.clientY);
              if (cropping) positionMenuSection(openImageMenu, imageActions);
              const firstAction = cropping ? (applyCrop.disabled ? cancelCrop : applyCrop)
                : openImageMenu.disabled ? editActions.find(action => !action.disabled) : openImageMenu;
              firstAction?.focus({preventScroll: true});
            });

            document.addEventListener('keydown', event => {
              if (!imageMenu.hidden && !event.target.closest?.('select, input') && !event.isComposing &&
                  !event.ctrlKey && !event.metaKey && !event.shiftKey) {
                const actions = [...imageMenu.querySelectorAll('button:not([hidden]):not(:disabled)')]
                  .filter(button => button.getClientRects().length);
                if (event.altKey) {
                  const action = actions.find(button => button.dataset.mnemonic === event.key.toLowerCase());
                  if (action) {
                    event.preventDefault();
                    if (!event.repeat) action.click();
                    return;
                  }
                } else if (event.key === 'ArrowRight' || event.key === 'ArrowLeft') {
                  const active = document.activeElement;
                  const entry = menuSections.find(([button, section]) => button === active || section.contains(active));
                  if (entry && !entry[0].disabled) {
                    const [button, section] = entry;
                    if (event.key === 'ArrowRight') {
                      button.click();
                      section.querySelector('button:not([hidden]):not(:disabled)')?.focus({preventScroll: true});
                    } else if (!section.hidden) {
                      setMenuSection(button, section, false);
                      button.focus({preventScroll: true});
                    }
                    event.preventDefault();
                    return;
                  }
                } else if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
                  const index = actions.indexOf(document.activeElement);
                  const next = event.key === 'ArrowDown' ? index + 1 : index < 0 ? actions.length - 1 : index - 1;
                  actions[(next + actions.length) % actions.length]?.focus({preventScroll: true});
                  event.preventDefault();
                  return;
                }
              }
              if (!event.repeat && event.altKey && (event.ctrlKey || event.metaKey) &&
                  !event.shiftKey && !event.getModifierState('AltGraph') && selectedImage?.isConnected && !preview) {
                if (event.code === 'KeyC' && !margins && selectedImage.naturalWidth) {
                  event.preventDefault();
                  startCrop();
                  return;
                }
                if ((event.code === 'KeyZ' || event.code === 'KeyY') && stepCropHistory(event.code === 'KeyY')) {
                  event.preventDefault();
                  return;
                }
              }
              if (margins && event.key === 'Enter' && !event.isComposing &&
                  !event.altKey && !event.ctrlKey && !event.metaKey && !event.shiftKey &&
                  !event.target.closest('button:not(#apply-crop)')) {
                event.preventDefault();
                if (!event.repeat && !applyCrop.disabled) applyCrop.click();
                return;
              }
              if (event.key !== 'Escape') return;
              if (!imageMenu.hidden) imageMenu.hidden = true;
              else if (margins) finishCrop();
              else return;
              event.preventDefault();
            });
            let cropDrag = null;
            cropRegion.addEventListener('pointerdown', event => {
              const handle = event.target.closest('.image-resize-handle');
              if (event.button !== 0 || !margins || !selectedImage?.isConnected) return;
              const bounds = selectedImage.getBoundingClientRect();
              if (!bounds.width || !bounds.height) return;
              event.preventDefault();
              const corner = handle?.dataset.corner;
              cropDrag = {
                pointerId: event.pointerId,
                startX: event.clientX,
                startY: event.clientY,
                width: bounds.width,
                height: bounds.height,
                initialMargins: [...margins],
                corner
              };
              (handle || cropRegion).setPointerCapture(event.pointerId);
            });

            cropRegion.addEventListener('pointermove', event => {
              if (!cropDrag || cropDrag.pointerId !== event.pointerId) return;
              const {startX, startY, width, height, initialMargins, corner} = cropDrag;
              const dx = (event.clientX - startX) * 100 / width;
              const dy = (event.clientY - startY) * 100 / height;
              const setMargin = (index, opposite, delta) => {
                const maximum = 99 - initialMargins[opposite];
                margins[index] = Math.max(0, Math.min(maximum, initialMargins[index] + delta));
              };
              if (corner) {
                const top = corner.startsWith('n');
                const left = corner.endsWith('w');
                setMargin(top ? 0 : 2, top ? 2 : 0, top ? dy : -dy);
                setMargin(left ? 3 : 1, left ? 1 : 3, left ? dx : -dx);
              } else {
                const [top, right, bottom, left] = initialMargins;
                const x = Math.max(-left, Math.min(right, dx));
                const y = Math.max(-top, Math.min(bottom, dy));
                margins = [top + y, right - x, bottom - y, left + x];
              }
              updateCropPreview();
            });

            cropRegion.addEventListener('lostpointercapture', () => { cropDrag = null; });
            applyCrop.addEventListener('click', () => {
              if (!margins || !selectedImage?.isConnected || applyCrop.disabled) return;
              const [top, right, bottom, left] = margins;
              const image = selectedImage;
              const x = Math.floor(image.naturalWidth * left / 100);
              const y = Math.floor(image.naturalHeight * top / 100);
              const width = Math.max(1, Math.ceil(image.naturalWidth * (1 - right / 100)) - x);
              const height = Math.max(1, Math.ceil(image.naturalHeight * (1 - bottom / 100)) - y);
              const displayWidth = Math.max(1, Math.round(image.getBoundingClientRect().width * width / image.naturalWidth));
              try {
                const canvas = document.createElement('canvas');
                canvas.width = width;
                canvas.height = height;
                canvas.getContext('2d').drawImage(image, x, y, width, height, 0, 0, width, height);
                const result = canvas.toDataURL('image/png');
                if (!result.startsWith('data:image/png;base64,') || result.length > 4 * 1024 * 1024) {
                  status.textContent = 'The cropped image could not fit in the draft.';
                  return;
                }
                const history = cropHistory.get(image) ?? {undo: [], redo: []};
                history.undo.push(imageCropState(image));
                history.redo.length = 0;
                cropHistory.set(image, history);
                imageMenu.hidden = true;
                image.src = result;
                setImageWidth(displayWidth);
                finishCrop();
                status.textContent = 'Image cropped.';
              } catch {
                status.textContent = 'This image could not be cropped.';
              }
            });

            imageSelection.addEventListener('pointerdown', event => {
              if (event.button !== 0 || margins || !selectedImage?.isConnected) return;
              const handle = event.target.closest('.image-resize-handle');
              if (!handle) return;
              event.preventDefault();
              const field = selectedImage.closest('.editor');
              const style = getComputedStyle(field);
              resizeDrag = {
                pointerId: event.pointerId,
                startX: event.clientX,
                direction: handle.dataset.corner.endsWith('w') ? -1 : 1,
                width: selectedImage.getBoundingClientRect().width,
                maximum: Math.floor(field.clientWidth - parseFloat(style.paddingLeft) - parseFloat(style.paddingRight))
              };
              handle.setPointerCapture(event.pointerId);
            });
            imageSelection.addEventListener('pointermove', event => {
              if (resizeDrag?.pointerId !== event.pointerId || !selectedImage?.isConnected) return;
              const width = Math.round(resizeDrag.width + (event.clientX - resizeDrag.startX) * resizeDrag.direction);
              setImageWidth(Math.max(1, Math.min(resizeDrag.maximum, width)));
            });
            imageSelection.addEventListener('lostpointercapture', () => { resizeDrag = null; });

            window.addEventListener('resize', positionImageSelection);
            document.addEventListener('scroll', positionImageSelection, true);
            document.addEventListener('click', event => {
              if (imageMenu.contains(event.target)) return;
              imageMenu.hidden = true;
              if (imageSelection.contains(event.target)) return;
              if (margins && selectedImage === event.target) return;
              const image = event.target.closest('.editor img');
              selectImage(!preview && image ? image : null);
            });

            document.getElementById('open').onclick = () => {
              if (canReplaceDraft()) window.location.href = 'https://certexam.invalid/open';
            };
            document.getElementById('save').onclick = () => { window.location.href = 'https://certexam.invalid/save'; };
            previewButton.onclick = () => {
              if (preview) return;
              if (activeExamView !== 'question-view') showView('question-view');
              window.togglePreview();
            };
            editQuestionTab.onclick = () => { if (preview) window.togglePreview(); };
            questionTabs.addEventListener('keydown', event => {
              if (!['ArrowLeft', 'ArrowRight', 'Home', 'End'].includes(event.key)) return;
              event.preventDefault();
              const tab = event.key === 'Home' ? editQuestionTab : event.key === 'End' ? previewButton :
                event.target === previewButton ? editQuestionTab : previewButton;
              if (!tab.disabled) { tab.focus(); tab.click(); }
            });
            const fontField = document.querySelector('[data-format="fontName"]');
            const sizeField = document.querySelector('[data-format="fontSize"]');
            const colorField = document.querySelector('[data-format="foreColor"]');
            const colorState = document.getElementById('color-state');

            function showField(field, label, supportedValue) {
              field.querySelector('[data-current]')?.remove();
              if (supportedValue) {
                field.value = supportedValue;
                return;
              }
              const option = new Option(label, '');
              option.dataset.current = 'true';
              option.disabled = true;
              field.add(option, 0);
              option.selected = true;
            }

            function updateToolbar(range) {
              for (const button of formatting)
                button.setAttribute('aria-pressed', String(document.queryCommandState(button.dataset.command)));
              const elements = [];
              if (!range.collapsed) {
                const walker = document.createTreeWalker(focused, NodeFilter.SHOW_TEXT);
                let text;
                while ((text = walker.nextNode())) {
                  if (!text.data.trim() || !range.intersectsNode(text) ||
                      (text === range.startContainer && range.startOffset === text.length) ||
                      (text === range.endContainer && range.endOffset === 0)) continue;
                  elements.push(text.parentElement);
                }
              }
              if (!elements.length) {
                const node = range.startContainer;
                elements.push(node.nodeType === Node.ELEMENT_NODE ? node : node.parentElement);
              }
              const computed = elements.map(element => getComputedStyle(element));
              const common = property => computed.every(style => style[property] === computed[0][property])
                ? computed[0][property] : null;
              const family = common('fontFamily');
              const firstFamily = value => value.split(',')[0].trim().replace(/^["']|["']$/g, '');
              const font = family && Array.from(fontField.options).find(option => option.value &&
                firstFamily(option.value).toLowerCase() === firstFamily(family).toLowerCase());
              showField(fontField, family ? firstFamily(family) : 'Mixed fonts', font?.value);
              const size = common('fontSize');
              const pixels = size ? parseFloat(size) : NaN;
              // A CSS inch is 96 pixels or 72 points, regardless of display scaling.
              const points = Math.round(pixels * 75) / 100;
              if (document.activeElement !== sizeField) {
                sizeField.value = Number.isFinite(points) ? points + ' pt' : '';
                sizeField.placeholder = Number.isFinite(points) ? '' : 'Mixed';
              }
              const color = common('color');
              const rgb = color?.match(/^rgb\(\s*(\d+),\s*(\d+),\s*(\d+)\s*\)$/);
              if (rgb) colorField.value = '#' + rgb.slice(1).map(x => Number(x).toString(16).padStart(2,'0')).join('');
              colorState.textContent = color ? '' : 'Mixed';
              colorField.title = color || 'Mixed text colors';
            }

            function rememberSelection() {
              if (!imageMenu.hidden) return;
              const selection = window.getSelection();
              if (!selection || selection.rangeCount === 0) return;
              const range = selection.getRangeAt(0);
              if (focused.contains(range.startContainer) && focused.contains(range.endContainer)) {
                // Moving focus between native windows can collapse the browser selection.
                if (range.collapsed && selectionRange && !selectionRange.collapsed &&
                    (formattingDetaching || document.getElementById('format-toolbar').hidden)) return;
                selectionRange = range.cloneRange();
                updateToolbar(range);
              }
            }

            function applyLineSpacing(value) {
              if (preview || !['1', '1.15', '1.5', '2'].includes(value)) return;
              const range = selectionRange;
              if (!range || !focused.contains(range.commonAncestorContainer)) return;
              restoreMenuSelection();

              const paragraphSelector = 'div, section, p, h1, h2, h3, li, td, th';
              const paragraphs = new Set();
              const looseNodes = new Set();
              function addParagraph(node) {
                const element = node.nodeType === Node.ELEMENT_NODE ? node : node.parentElement;
                const paragraph = element.closest(paragraphSelector);
                if (paragraph && paragraph !== focused && focused.contains(paragraph)) {
                  paragraphs.add(paragraph);
                } else if (node !== focused) {
                  while (node.parentNode !== focused) node = node.parentNode;
                  looseNodes.add(node);
                }
              }

              if (range.collapsed) {
                const node = range.startContainer;
                addParagraph(node === focused ? node.childNodes[range.startOffset] ?? node.lastChild ?? node : node);
              } else {
                const walker = document.createTreeWalker(focused, NodeFilter.SHOW_TEXT | NodeFilter.SHOW_ELEMENT);
                for (let node = walker.nextNode(); node; node = walker.nextNode()) {
                  if (!range.intersectsNode(node)) continue;
                  if (node.nodeType === Node.TEXT_NODE) {
                    if (!node.data.trim() ||
                        (node === range.startContainer && range.startOffset === node.length) ||
                        (node === range.endContainer && range.endOffset === 0)) continue;
                  } else if (!node.matches('br, img')) continue;
                  addParagraph(node);
                }
              }

              // Store spacing on a block even when the pasted content has only inline markup.
              if (looseNodes.size) {
                const start = [range.startContainer, range.startOffset];
                const end = [range.endContainer, range.endOffset];
                let run = [];
                const wrapRun = () => {
                  if (run.some(node => looseNodes.has(node))) {
                    const paragraph = document.createElement('div');
                    focused.insertBefore(paragraph, run[0]);
                    paragraph.append(...run);
                    paragraphs.add(paragraph);
                  }
                  run = [];
                };
                for (const child of [...focused.childNodes]) {
                  if (child.nodeType === Node.ELEMENT_NODE && child.matches(paragraphSelector + ', ul, ol, table'))
                    wrapRun();
                  else run.push(child);
                }
                wrapRun();
                if (start[0] !== focused && end[0] !== focused) {
                  range.setStart(...start);
                  range.setEnd(...end);
                  const selection = window.getSelection();
                  selection.removeAllRanges();
                  selection.addRange(range);
                }
              }
              for (const paragraph of paragraphs) {
                paragraph.style.lineHeight = value;
                paragraph.style.marginTop = '0';
                paragraph.style.marginBottom = '0';
                for (const inline of paragraph.querySelectorAll('[style]')) {
                  if (inline.closest(paragraphSelector) === paragraph) inline.style.removeProperty('line-height');
                }
              }
              if (!paragraphs.size) return;
              dirty = true;
              rememberSelection();
            }

            function applyPointSize(value) {
              if (preview) return;
              const match = value.trim().match(/^(\d+(?:[.,]\d+)?|[.,]\d+)\s*(?:pt)?$/i);
              const points = match ? Number(match[1].replace(',', '.')) : NaN;
              if (!Number.isFinite(points) || points <= 0) {
                status.textContent = 'Enter a font size greater than zero.';
                return;
              }
              const range = selectionRange;
              if (!range || range.collapsed || !focused.contains(range.commonAncestorContainer)) {
                status.textContent = 'Select text to change its font size.';
                return;
              }
              restoreMenuSelection();
              // Let the editing engine split the selected runs before replacing its legacy size marker.
              const marker = 'font[size="7"]';
              const existing = new Set(focused.querySelectorAll(marker));
              document.execCommand('styleWithCSS', false, false);
              try {
                if (document.execCommand('fontSize', false, '7')) {
                  for (const font of focused.querySelectorAll(marker)) {
                    if (existing.has(font)) continue;
                    font.removeAttribute('size');
                    font.style.fontSize = points + 'pt';
                  }
                  dirty = true;
                  status.textContent = 'Font size set to ' + points + ' pt.';
                }
              } finally {
                document.execCommand('styleWithCSS', false, true);
              }
              rememberSelection();
            }

            function applyFormatting(command, value = null) {
              if (preview) return;
              const range = selectionRange;
              focused.focus();
              if (range && focused.contains(range.startContainer) && focused.contains(range.endContainer)) {
                const selection = window.getSelection();
                selection.removeAllRanges();
                selection.addRange(range);
              }
              document.execCommand('styleWithCSS', false, true);
              if (document.execCommand(command, false, value)) dirty = true;
              rememberSelection();
            }

            const linkButton = document.getElementById('insert-link');
            const linkDialog = document.getElementById('link-dialog');
            const linkForm = document.getElementById('link-form');
            const linkText = document.getElementById('link-text');
            const linkAddress = document.getElementById('link-url');
            const linkError = document.getElementById('link-error');
            let linkRange = null;
            let existingLink = null;

            function webAddress(value) {
              try {
                const url = new URL(value.trim());
                return ['http:', 'https:'].includes(url.protocol) ? url.href : null;
              } catch {
                return null;
              }
            }

            function openLinkInBrowser(href) {
              window.location.href = 'https://certexam.invalid/open-link?url=' + encodeURIComponent(href);
            }

            function openLinkDialog() {
              if (preview || linkDialog.open) return;
              rememberSelection();
              linkRange = selectionRange?.cloneRange() || document.createRange();
              if (!focused.contains(linkRange.startContainer) || !focused.contains(linkRange.endContainer)) {
                linkRange.selectNodeContents(focused);
                linkRange.collapse(false);
              }
              const container = linkRange.commonAncestorContainer;
              existingLink = (container.nodeType === Node.ELEMENT_NODE ? container : container.parentElement)?.closest('a');
              if (existingLink && !focused.contains(existingLink)) existingLink = null;
              document.getElementById('link-heading').textContent = existingLink ? 'Edit link' : 'Insert link';
              linkText.value = existingLink?.textContent ?? linkRange.toString();
              linkAddress.value = existingLink?.getAttribute('href') || '';
              linkError.textContent = '';
              linkDialog.showModal();
              linkAddress.focus();
            }

            linkButton.onmousedown = event => event.preventDefault();
            linkButton.onclick = openLinkDialog;
            document.getElementById('cancel-link').onclick = () => linkDialog.close();
            linkForm.addEventListener('submit', event => {
              event.preventDefault();
              const href = webAddress(linkAddress.value);
              if (!href) {
                linkError.textContent = 'Enter a full address beginning with https:// or http://.';
                linkAddress.focus();
                return;
              }

              const label = linkText.value.trim() || href;
              linkDialog.close();
              focused.focus();
              const selection = window.getSelection();
              selection.removeAllRanges();
              if (existingLink?.isConnected && label === existingLink.textContent) {
                existingLink.setAttribute('href', href);
                selection.addRange(linkRange);
                dirty = true;
                return;
              }
              if (existingLink?.isConnected) linkRange.selectNode(existingLink);
              selection.addRange(linkRange);

              if (!linkRange.collapsed && label === linkRange.toString() && !existingLink) {
                if (document.execCommand('createLink', false, href)) dirty = true;
              } else {
                const link = document.createElement('a');
                link.href = href;
                link.textContent = label;
                if (document.execCommand('insertHTML', false, link.outerHTML)) dirty = true;
              }
              rememberSelection();
            });
            for (const field of editors) {
              field.addEventListener('keydown', event => {
                if ((event.ctrlKey || event.metaKey) && !event.altKey && !event.shiftKey && event.code === 'KeyK') {
                  event.preventDefault();
                  openLinkDialog();
                }
              });
            }

            document.addEventListener('selectionchange', rememberSelection);
            for (const button of formatting) {
              button.onmousedown = event => event.preventDefault();
              button.onclick = () => applyFormatting(button.dataset.command);
            }
            for (const field of formatFields) {
              field.addEventListener('pointerdown', rememberSelection);
              if (field === sizeField) {
                field.addEventListener('focus', () => field.select());
                field.addEventListener('keydown', event => {
                  if (event.key !== 'Enter' || event.isComposing) return;
                  event.preventDefault();
                  applyPointSize(field.value);
                });
              } else {
                field.addEventListener('change', () => {
                  if (field.dataset.format === 'lineSpacing') {
                    applyLineSpacing(field.value);
                    field.value = '';
                  } else if (field.value) {
                    applyFormatting(field.dataset.format, field.value);
                  }
                });
              }
            }
            window.documentSaved = () => { dirty = false; status.textContent = 'Draft saved.'; };
            function cleanMarkup(html) {
              const source = new DOMParser().parseFromString(html, 'text/html');
              const allowed = new Set(['DIV','SECTION','P','SPAN','BR','TABLE','THEAD','TBODY','TFOOT','TR','TH','TD','COLGROUP','COL',
                'STRONG','B','FONT','EM','I','U','S','SUB','SUP','UL','OL','LI','IMG','A','H1','H2','H3']);
              const blocked = new Set(['SCRIPT','STYLE','IFRAME','OBJECT','EMBED','LINK','META','SVG','MATH']);
              const styles = ['background-color','color','font-family','font-size','font-weight','font-style','text-decoration',
                'text-align','vertical-align','white-space','line-height','width','height','padding','padding-top','padding-right',
                'padding-bottom','padding-left','border','border-top','border-right','border-bottom','border-left',
                'border-collapse','border-spacing','margin','margin-top','margin-bottom'];
              const rules = [];
              for (const style of source.querySelectorAll('style')) {
                // Parse in an unattached stylesheet. Only allowlisted declarations reach the editor.
                const css = new CSSStyleSheet();
                css.replaceSync(style.textContent);
                for (const rule of css.cssRules) {
                  if (rule.type !== CSSRule.STYLE_RULE) continue;
                  for (const selector of rule.selectorText.split(',')) {
                    const specificity = [
                      (selector.match(/#[\w-]+/g) || []).length,
                      (selector.match(/[.\[][\w-]+/g) || []).length,
                      (selector.match(/(?:^|[\s>+~])\w+/g) || []).length
                    ];
                    rules.push({selector, style: rule.style, specificity});
                  }
                }
              }
              rules.sort((a,b) => a.specificity[0]-b.specificity[0] ||
                a.specificity[1]-b.specificity[1] || a.specificity[2]-b.specificity[2]);

              function applyStyle(result, declaration) {
                for (const property of styles) {
                  const value = declaration.getPropertyValue(property);
                  if (value && !/(?:url\s*\(|expression\s*\()/i.test(value))
                    result.style.setProperty(property, value, declaration.getPropertyPriority(property));
                }
              }

              function copy(node, parent) {
                if (node.nodeType === Node.TEXT_NODE) { parent.append(document.createTextNode(node.data)); return; }
                if (node.nodeType !== Node.ELEMENT_NODE || blocked.has(node.tagName)) return;
                if (!allowed.has(node.tagName)) { Array.from(node.childNodes).forEach(child => copy(child,parent)); return; }
                if (node.tagName === 'IMG' && !/^data:image\/(?:png|jpeg|gif|bmp);base64,/i.test(node.getAttribute('src') || '')) return;
                const result = document.createElement(node.tagName);
                for (const rule of rules) {
                  if (node.matches(rule.selector)) applyStyle(result, rule.style);
                }
                applyStyle(result, node.style);
                for (const attr of ['colspan','rowspan','width','height','border','cellpadding','cellspacing']) {
                  const value = node.getAttribute(attr);
                  if (value && /^\d{1,4}%?$/.test(value)) result.setAttribute(attr,value);
                }
                if (node.tagName === 'FONT') {
                  const color = node.getAttribute('color');
                  const face = node.getAttribute('face');
                  const size = node.getAttribute('size');
                  if (color && !result.style.color && CSS.supports('color', color)) result.style.color = color;
                  if (face && !result.style.fontFamily && CSS.supports('font-family', face)) result.style.fontFamily = face;
                  if (size && !result.style.fontSize && /^[1-7]$/.test(size))
                    result.style.fontSize = [10,13,16,18,24,32,48][Number(size)-1] + 'px';
                }
                const fill = node.getAttribute('bgcolor');
                if (fill && !result.style.backgroundColor && /^#?[0-9a-f]{6}$/i.test(fill))
                  result.style.backgroundColor = '#' + fill.replace(/^#/, '');
                if (node.tagName === 'A') {
                  const href = webAddress(node.getAttribute('href') || '');
                  if (href) result.setAttribute('href', href);
                }
                if (node.tagName === 'IMG') {
                  result.setAttribute('src', node.getAttribute('src'));
                  result.setAttribute('alt', node.getAttribute('alt') || '');
                }
                for (const child of node.childNodes) copy(child,result);
                parent.append(result);
              }

              const clean = document.createElement('div');
              for (const child of source.body.childNodes) copy(child,clean);
              return clean;
            }

            window.openDocument = html => {
              selectImage(null);
              const source = new DOMParser().parseFromString(html, 'text/html');
              const questionSection = source.body.querySelector(':scope > #certexam-question');
              const explanationSection = source.body.querySelector(':scope > #certexam-explanation');
              editor.replaceChildren(...cleanMarkup(questionSection ? questionSection.innerHTML : html).childNodes);
              explanation.replaceChildren(...cleanMarkup(explanationSection ? explanationSection.innerHTML : '').childNodes);
              dirty = false;
              selectionRange = null;
              if (preview) window.togglePreview();
              editor.focus();
              status.textContent = 'Draft reopened.';
            };

            const examNavigation = document.getElementById('exam-navigation');
            const examNumber = document.getElementById('exam-number');
            const saveExam = document.getElementById('save-exam');
            const saveExamAs = document.getElementById('save-exam-as');
            const printExam = document.getElementById('print-exam');
            let examBaseline = [];
            let examChanged = false;
            const addQuestion = document.getElementById('add-question');
            const questionTypeDialog = document.getElementById('question-type-dialog');
            const questionTypeForm = document.getElementById('question-type-form');
            const answers = document.getElementById('question-answers');
            const answerOptions = document.getElementById('answer-options');
            const addChoice = document.getElementById('add-choice');
            let answerBaseline = '';
            let multipleChoice = false;
            const choiceProperties = document.getElementById('choice-properties');
            const answerTypeField = document.getElementById('question-answer-type');
            const shuffleField = document.getElementById('question-shuffle');
            const complexityField = document.getElementById('question-complexity');
            const lastChoiceLetter = document.getElementById('last-choice-letter');
            const choiceCount = document.getElementById('question-choice-count');
            const objectiveOptions = document.getElementById('objective-options');
            let assignedObjectives = [];
            for (let n = 1; n <= 26; n++) choiceCount.add(new Option(String(n), String(n)));

            function updateChoiceControls() {
              const count = answerOptions.children.length;
              choiceCount.value = count;
              lastChoiceLetter.value = count ? String.fromCharCode(64 + count) : '';
              addChoice.disabled = count >= 26;
            }

            function renderObjectiveOptions() {
              objectiveOptions.replaceChildren();
              for (const objective of catalog?.objectives ?? []) {
                const row = document.createElement('label');
                const box = document.createElement('input');
                box.type = 'checkbox';
                box.checked = assignedObjectives.includes(objective.Id);
                box.onchange = () => {
                  assignedObjectives = box.checked ? [...assignedObjectives, objective.Id] :
                    assignedObjectives.filter(id => id !== objective.Id);
                  const question = catalogQuestions[selectedQuestion.number - 1];
                  if (question) question.objectives = [...assignedObjectives];
                  renderSections();
                };
                row.append(box, document.createTextNode([objective.Code, objective.Title].filter(Boolean).join(' — ')));
                objectiveOptions.append(row);
              }
              if (!objectiveOptions.children.length) objectiveOptions.textContent = 'No objectives in this exam.';
            }

            function resizeChoices(count) {
              const previous = answerOptions.children.length;
              if (count >= 1 && count <= 26) {
                const removed = [...answerOptions.children].slice(count);
                const hasContent = removed.some(row => row.dataset.rich === 'true' ||
                  row.querySelector('input[type="text"]').value.trim() || row.firstElementChild.checked);
                if (!hasContent || window.confirm('Remove the choices beyond ' + String.fromCharCode(64 + count) + '?')) {
                  while (answerOptions.children.length < count) appendChoice('', false, false);
                  while (answerOptions.children.length > count) answerOptions.lastElementChild.remove();
                }
              }
              if (previous !== answerOptions.children.length) examChanged = true;
              updateChoiceControls();
            }

            answerTypeField.onchange = () => {
              const multiple = answerTypeField.value === 'multiple';
              const keys = [...answerOptions.querySelectorAll('[name="correct-answer"]')];
              const correct = keys.filter(key => key.checked);
              if (!multiple && correct.length > 1 &&
                  !window.confirm('Keep the first marked answer and clear the other marks?')) {
                answerTypeField.value = 'multiple';
                return;
              }
              for (const key of keys) {
                const checked = key.checked && (multiple || key === correct[0]);
                key.type = multiple ? 'checkbox' : 'radio';
                key.checked = checked;
              }
              multipleChoice = multiple;
              document.getElementById('answer-instructions').textContent =
                multiple ? 'Mark all correct choices.' : 'Mark one correct choice.';
              selectedQuestion.answerType = multiple ? 'Multiple select' : 'Single select';
              refreshSelectionProperties();
            };
            choiceCount.onchange = () => resizeChoices(Number(choiceCount.value));
            lastChoiceLetter.onchange = () => {
              const letter = lastChoiceLetter.value.trim().toUpperCase();
              resizeChoices(/^[A-Z]$/.test(letter) ? letter.charCodeAt(0) - 64 : 0);
            };
            document.getElementById('manage-question-catalog').onclick = () => document.getElementById('manage-catalog').click();

            function readAnswers() {
              return JSON.stringify({
                Choices: [...answerOptions.querySelectorAll('input[type="text"]')].map(input => input.value),
                Correct: [...answerOptions.querySelectorAll('input[name="correct-answer"]')]
                  .flatMap((input, index) => input.checked ? [index] : []),
                Multiple: multipleChoice,
                Shuffle: shuffleField.checked,
                Complexity: complexityField.valueAsNumber,
                Objectives: assignedObjectives,
                PreserveRich: [...answerOptions.children].map(row => row.dataset.rich === 'true')
              });
            }

            function appendChoice(value, correct, rich) {
              const letter = String.fromCharCode(65 + answerOptions.children.length);
              const row = document.createElement('label');
              row.dataset.rich = String(!!rich);
              const key = document.createElement('input');
              key.type = multipleChoice ? 'checkbox' : 'radio';
              key.name = 'correct-answer';
              key.checked = correct;
              key.setAttribute('aria-label', 'Mark choice ' + letter + ' correct');
              const text = document.createElement('input');
              text.type = 'text';
              text.value = value ?? '';
              if (rich && !text.value) text.placeholder = 'Formatted choice';
              text.setAttribute('aria-label', 'Choice ' + letter);
              row.append(key, document.createTextNode(letter + '.'), text);
              answerOptions.append(row);
              return text;
            }

            let previewChoiceHtml = [];
            function showAnswers(choices) {
              previewChoiceHtml = choices?.previewHtml ?? [];
              answerOptions.replaceChildren();
              answers.hidden = !choices;
              if (!choices) {
                answerBaseline = '';
                return;
              }
              multipleChoice = choices.multiple;
              answerTypeField.value = multipleChoice ? 'multiple' : 'single';
              shuffleField.checked = choices.shuffle ?? true;
              complexityField.value = choices.complexity ?? 5;
              assignedObjectives = [...(choices.objectives ?? [])];
              document.getElementById('assign-objectives').open = false;
              renderObjectiveOptions();
              document.getElementById('answer-instructions').textContent =
                multipleChoice ? 'Mark all correct choices.' : 'Mark one correct choice.';
              (choices.values ?? []).forEach((value, index) =>
                appendChoice(value, choices.correct?.includes(index), choices.rich?.[index]));
              updateChoiceControls();
              answerBaseline = readAnswers();
            }

            addChoice.onclick = () => {
              if (answerOptions.children.length >= 26) return;
              appendChoice('', false, false).focus();
              updateChoiceControls();
            };
            document.getElementById('new-exam').onclick = () => {
              if (canReplaceDraft()) window.location.href = 'https://certexam.invalid/new-exam';
            };
            let newQuestionCaseId = null;
            function openQuestionType(caseId) {
              newQuestionCaseId = caseId;
              questionTypeForm.reset();
              questionTypeDialog.showModal();
            }
            addQuestion.onclick = () => openQuestionType(activeExamView === 'case-view' ? activeCaseId :
              activeExamView === 'question-view' ? catalogQuestions[(selectedQuestion?.number ?? 0) - 1]?.caseStudyId : null);
            document.getElementById('cancel-question-type').onclick = () => questionTypeDialog.close();
            questionTypeForm.addEventListener('submit', event => {
              event.preventDefault();
              const type = new FormData(questionTypeForm).get('question-type');
              questionTypeDialog.close();
              if (newQuestionCaseId) sendExamAction('case/add-' + type + '/' + encodeURIComponent(newQuestionCaseId));
              else sendExamAction('add-question/' + type);
            });
            const tree = document.getElementById('practice-set-tree');
            const examRoot = document.getElementById('exam-root');
            const examRootRow = document.getElementById('exam-root-row');
            const toggleExamTree = document.getElementById('toggle-exam-tree');
            function setExamExpanded(expanded) {
              tree.hidden = !expanded;
              toggleExamTree.textContent = expanded ? '▾' : '▸';
              toggleExamTree.setAttribute('aria-expanded', String(expanded));
              toggleExamTree.setAttribute('aria-label', expanded ? 'Collapse practice sets' : 'Expand practice sets');
            }
            toggleExamTree.onclick = () => setExamExpanded(tree.hidden);

            const workspaceLayout = document.getElementById('workspace');
            const sidebar = document.getElementById('explorer');
            const explorerPanel = sidebar.firstElementChild;
            const dockablePanes = [explorerPanel, document.getElementById('explorer-details'),
              document.getElementById('application-menu'), document.getElementById('exam-toolbar'),
              document.getElementById('format-toolbar')];

            function refreshDockLayout() {
              const docked = dockablePanes.slice(0, 2).filter(pane => !pane.hidden).length;
              sidebar.toggleAttribute('data-one-docked', docked === 1);
              workspaceLayout.toggleAttribute('data-no-docked', docked === 0);
            }

            const paneKeys = new WeakMap();
            const paneTargets = new Map();
            let nextPaneKey = 1;
            const paneInputs = 'button, input, select, textarea, summary';

            window.setPaneState = (index, state) => {
              const pane = dockablePanes[index];
              pane.hidden = state !== 'docked';
              pane.toggleAttribute('data-detached', pane.hidden);
              pane.dataset.paneState = state;
              if (index === 4) formattingDetaching = false;
              refreshDockLayout();
              refreshFormattingControls();
            };

            const paneRoute = 'https://certexam.invalid/pane/';
            function requestPane(action, index) {
              if (index === 4) {
                rememberSelection();
                formattingDetaching = true;
              }
              window.location.href = paneRoute + action + '/' + index;
            }
            document.getElementById('reset-pane-layout').onclick = () => {
              window.location.href = paneRoute + 'reset';
            };
            dockablePanes.forEach((pane, index) => {
              const header = pane.querySelector('.pane-header, .bar-grip');
              let drag = null;
              header.addEventListener('pointerdown', event => {
                if (event.button !== 0 || event.target.closest('button')) return;
                drag = {id: event.pointerId, x: event.clientX, y: event.clientY};
                header.setPointerCapture(event.pointerId);
              });
              header.addEventListener('pointermove', event => {
                if (drag?.id !== event.pointerId) return;
                if (Math.hypot(event.clientX - drag.x, event.clientY - drag.y) < 8) return;
                drag = null;
                requestPane('drag', index);
              });
              header.addEventListener('lostpointercapture', () => { drag = null; });
            });
            document.getElementById('float-menu').onclick = () => { window.location.href = paneRoute + 'open/2'; };
            document.getElementById('float-toolbar').onclick = () => { window.location.href = paneRoute + 'open/3'; };
            const floatFormatting = document.getElementById('float-formatting');
            floatFormatting.onclick = () => requestPane('open', 4);
            window.resetPaneLayout = () => {
              dockablePanes.forEach((_, index) => window.setPaneState(index, 'docked'));
              restorePaneSizes(0, 0);
            };

            const dockTarget = document.createElement('div');
            dockTarget.id = 'pane-dock-target';
            dockTarget.hidden = true;
            document.body.append(dockTarget);
            window.previewPaneDock = (index, x, y, finished) => {
              dockTarget.hidden = true;
              if (dockablePanes[index]?.dataset.paneState !== 'floating') return false;
              let left, top, width, height;
              if (index < 2) {
                const workspace = workspaceLayout.getBoundingClientRect();
                const sidebarBounds = sidebar.getBoundingClientRect();
                left = workspace.left + 12;
                top = Math.max(0, workspace.top + 12);
                width = sidebarBounds.width || Math.min(260, workspace.width / 3);
                const available = Math.max(0, Math.min(workspace.bottom, innerHeight) - top - 12);
                height = available / 2;
                if (index === 1) top += height;
              } else if (index < 4) {
                const menu = dockablePanes[2].getBoundingClientRect();
                const toolbar = dockablePanes[3].getBoundingClientRect();
                left = 0;
                width = innerWidth;
                height = 38;
                top = index === 2 ? (toolbar.height ? toolbar.top : workspaceLayout.getBoundingClientRect().top) :
                  (menu.height ? menu.bottom : workspaceLayout.getBoundingClientRect().top);
              } else {
                const instructions = document.getElementById('instructions');
                if (!instructions.getClientRects().length) return false;
                const bounds = instructions.getBoundingClientRect();
                left = bounds.left;
                top = bounds.top - 10;
                width = bounds.width;
                height = 44;
              }
              if (top >= innerHeight || top + height <= 0 || height <= 0) return false;
              const hit = x >= left && x < left + width && y >= Math.max(0, top) && y < Math.min(innerHeight, top + height);
              if (!finished) {
                Object.assign(dockTarget.style, {left: left + 'px', top: top + 'px', width: width + 'px', height: height + 'px'});
                dockTarget.toggleAttribute('data-hot', hit);
                dockTarget.hidden = false;
              }
              return hit;
            };
            window.clearPaneDockTarget = () => { dockTarget.hidden = true; };

            window.paneSnapshot = index => {
              const pane = dockablePanes[index];
              if (pane?.dataset.paneState !== 'floating') return '';
              const clone = pane.cloneNode(true);
              clone.hidden = false;
              clone.removeAttribute('data-detached');
              const originals = pane.querySelectorAll(paneInputs);
              const controls = clone.querySelectorAll(paneInputs);
              const targets = new Map();
              originals.forEach((element, i) => {
                let key = paneKeys.get(element);
                if (!key) {
                  key = String(nextPaneKey++);
                  paneKeys.set(element, key);
                }
                targets.set(key, element);
                const control = controls[i];
                control.dataset.paneKey = key;
                if (element.tagName === 'SELECT') {
                  Array.from(control.options).forEach((option, optionIndex) =>
                    option.toggleAttribute('selected', optionIndex === element.selectedIndex));
                } else if (element.tagName === 'TEXTAREA') {
                  control.textContent = element.value;
                } else if (element.tagName === 'INPUT') {
                  control.setAttribute('value', element.value);
                  control.toggleAttribute('checked', element.checked);
                }
              });
              let menuHtml = '';
              if (index === 0 && !explorerMenu.hidden) {
                const menu = explorerMenu.cloneNode(true);
                const menuButtons = menu.querySelectorAll('button');
                explorerMenu.querySelectorAll('button').forEach((command, i) => {
                  let key = paneKeys.get(command);
                  if (!key) {
                    key = String(nextPaneKey++);
                    paneKeys.set(command, key);
                  }
                  targets.set(key, command);
                  menuButtons[i].dataset.paneKey = key;
                });
                menuHtml = menu.outerHTML;
              }
              paneTargets.set(index, targets);
              return clone.outerHTML + menuHtml;
            };

            window.handlePaneAction = (index, action, key, value, checked) => {
              const element = paneTargets.get(index)?.get(key);
              if (!element?.isConnected || element.disabled || !dockablePanes[index].hidden) return;
              if (action === 'context' && index === 0 && element.matches(contextSelector)) {
                const [x, y] = value.split(',').map(Number);
                openExplorerMenu(element, x, y);
              } else if (action === 'dismiss' && index === 0) {
                closeExplorerMenu();
              } else if (action === 'click') {
                element.click();
              } else if (action === 'change' && element === sizeField) {
                applyPointSize(value);
              } else if (action === 'find') {
                element.value = value;
                element.dispatchEvent(new Event('input', {bubbles: true}));
                document.getElementById('find-next').click();
              } else if (action === 'input' || action === 'change') {
                if (element.type === 'checkbox' || element.type === 'radio') element.checked = checked;
                else element.value = value;
                element.dispatchEvent(new Event(action, {bubbles: true}));
              }
            };

            let paneWidth = 0;
            let paneHeight = 0;

            function persistPaneSizes() {
              window.location.href = 'https://certexam.invalid/pane-layout/' + paneWidth + '/' + paneHeight;
            }

            function bindPaneResize(handle, axis, measure, resize) {
              const horizontal = axis === 'x';
              const position = event => horizontal ? event.clientX : event.clientY;
              let drag = null;
              handle.addEventListener('pointerdown', event => {
                if (event.button !== 0) return;
                event.preventDefault();
                drag = {id: event.pointerId, start: position(event), size: measure()};
                handle.setPointerCapture(event.pointerId);
              });
              handle.addEventListener('pointermove', event => {
                if (drag?.id === event.pointerId) resize(drag.size + position(event) - drag.start);
              });
              handle.addEventListener('lostpointercapture', () => {
                if (drag && measure() !== drag.size) persistPaneSizes();
                drag = null;
              });
              handle.addEventListener('keydown', event => {
                const decrease = horizontal ? 'ArrowLeft' : 'ArrowUp';
                const increase = horizontal ? 'ArrowRight' : 'ArrowDown';
                if (event.key !== decrease && event.key !== increase) return;
                event.preventDefault();
                resize(measure() + (event.key === increase ? 24 : -24));
                persistPaneSizes();
              });
            }

            function restorePaneSizes(width, height) {
              paneWidth = width;
              paneHeight = height;
              const widthLimit = Math.max(228, workspaceLayout.clientWidth - 360);
              const heightLimit = Math.max(195, innerHeight - 160);
              if (width) workspaceLayout.style.setProperty('--sidebar-width', Math.max(228, Math.min(widthLimit, width)) + 'px');
              else workspaceLayout.style.removeProperty('--sidebar-width');
              if (height) sidebar.style.setProperty('--explorer-height', Math.max(195, Math.min(heightLimit, height)) + 'px');
              else sidebar.style.removeProperty('--explorer-height');
              sidebar.toggleAttribute('data-sized', height > 0);
            }

            window.addEventListener('resize', () => restorePaneSizes(paneWidth, paneHeight));
            bindPaneResize(document.getElementById('sidebar-resize'), 'x', () => sidebar.offsetWidth,
              width => restorePaneSizes(Math.max(228, Math.min(workspaceLayout.clientWidth - 360, width)), paneHeight));
            bindPaneResize(document.getElementById('explorer-resize'), 'y', () => explorerPanel.offsetHeight,
              height => restorePaneSizes(paneWidth, Math.max(195, Math.min(innerHeight - 160, height))));
            restorePaneSizes(0, 0);
            examRoot.onclick = () => {
              selectPracticeSet(null);
              showView('exam-properties');
            };
            const search = document.getElementById('explorer-search');
            const views = document.getElementById('exam-views');
            const propertyFields = [...document.querySelectorAll('[data-property]')];

            const addCase = document.getElementById('add-case-study');
            const caseView = document.getElementById('case-view');
            const caseTitle = document.getElementById('case-title');
            const caseScenario = document.getElementById('case-scenario');
            const caseExhibits = document.getElementById('case-exhibits');
            const questionCase = document.getElementById('question-case-study');
            let studies = new Map();
            let activeCaseId = null;
            addCase.onclick = () => sendExamAction('case/create');
            document.getElementById('add-case-question').onclick = () => openQuestionType(activeCaseId);
            document.getElementById('delete-case-study').onclick = () => deleteCaseStudy(activeCaseId);
            function deleteCaseStudy(id) {
              const study = studies.get(id);
              if (!study) return;
              const count = catalogQuestions.filter(question => question.caseStudyId === id).length;
              if (window.confirm('Delete ' + (study.title || 'this case study') + ', its exhibits, and its ' + count + ' linked question(s) from this draft?'))
                sendExamAction('case/delete/' + encodeURIComponent(id));
            }
            document.getElementById('attach-case-exhibit').onclick = () =>
              sendExamAction('case/attach/' + encodeURIComponent(activeCaseId));
            for (const field of [caseTitle, caseScenario]) field.oninput = () => {
              examChanged = true;
              const study = studies.get(activeCaseId);
              if (!study) return;
              study.title = caseTitle.value;
              study.scenario = caseScenario.value;
              const group = [...tree.children].find(row => row.dataset.case === activeCaseId);
              if (group) group.querySelector('summary').textContent = (study.title || 'Case Study') + ' (' + (group.children.length - 1) + ')';
            };
            questionCase.onchange = () => sendExamAction('case/link/' + encodeURIComponent(questionCase.value));
            function renderCase(id) {
              const study = studies.get(id);
              if (!study) return;
              activeCaseId = id;
              caseTitle.value = study.title ?? '';
              caseScenario.value = study.scenario ?? '';
              caseExhibits.replaceChildren();
              for (const [index, name] of (study.exhibits ?? []).entries()) {
                const row = document.createElement('li');
                const remove = document.createElement('button');
                remove.type = 'button';
                remove.textContent = 'Remove';
                remove.setAttribute('aria-label', 'Remove ' + name);
                remove.onclick = () => sendExamAction('case/remove-exhibit/' + encodeURIComponent(id) + '/' + index);
                row.append(document.createTextNode(name ?? ''), remove);
                caseExhibits.append(row);
              }
              const group = [...tree.children].find(row => row.dataset.case === id);
              if (group) group.open = true;
              showView('case-view');
            }

            let workspaceMode = 'welcome';
            let activeExamView = 'question-view';
            let selectedQuestion = null;
            let practiceSetNames = new Map();
            let selectedPracticeSet = null;
            let canPasteQuestion = false;
            const organizeActions = [...document.querySelectorAll('[data-organize]')];
            function refreshOrganizeActions() {
              for (const button of organizeActions) {
                const action = button.dataset.organize;
                button.disabled = workspaceMode !== 'exam' ||
                  (action === 'paste' ? !canPasteQuestion || !selectedPracticeSet :
                   !selectedQuestion || activeExamView !== 'question-view');
              }
            }
            for (const button of organizeActions) button.onclick = () => {
              organize(button.dataset.organize, null, selectedPracticeSet);
            };
            function organize(action, questionNumber, setId) {
              if (action === 'delete-set') {
                const title = practiceSetNames.get(setId);
                const count = catalogQuestions.filter(question => question.set === setId && !question.caseStudy).length;
                if (!window.confirm('Delete ' + title + ' and its ' + count + ' standard question(s) from this draft?')) return;
              }
              if (action === 'delete-question' && !window.confirm('Delete ' + (catalogQuestions[(questionNumber ?? selectedQuestion?.number) - 1]?.name || 'this question') + ' from this draft?')) return;
              const target = questionNumber ? '/' + questionNumber : '';
              sendExamAction('organize/' + action + target, setId);
            }
            window.questionCopied = () => {
              canPasteQuestion = true;
              refreshOrganizeActions();
              status.textContent = 'Question copied. Select a practice set to paste it.';
            };
            const addPracticeSet = document.getElementById('add-practice-set');
            addPracticeSet.onclick = () => sendExamAction('add-practice-set');

            function refreshSelectionProperties() {
              const question = activeExamView === 'question-view' && selectedQuestion;
              document.getElementById('exam-summary').hidden = workspaceMode !== 'exam' || !!question;
              document.getElementById('question-summary').hidden = !question;
              choiceProperties.hidden = !question || answers.hidden || preview;
              document.getElementById('summary-answer-type-label').hidden = !choiceProperties.hidden;
              document.getElementById('summary-answer-type').hidden = !choiceProperties.hidden;
              questionCase.disabled = preview || !studies.size;
              if (!question) return;
              const info = catalogQuestions[question.number - 1];
              document.getElementById('summary-question-name').textContent = info?.name || 'Question ' + question.number;
              document.getElementById('summary-answer-type').textContent = question.answerType || 'Question';
              document.getElementById('summary-practice-set').textContent = practiceSetNames.get(info?.set) || 'Unassigned';
              document.getElementById('summary-question-context').textContent = question.caseStudy ? 'Case Study' : 'Standard Exam';
              questionCase.replaceChildren(new Option('Standard question', ''));
              for (const [id, study] of studies) questionCase.add(new Option(study.title || 'Case Study', id));
              questionCase.value = info?.caseStudyId ?? '';

              const ids = new Set(answers.hidden ? info?.objectives ?? [] : assignedObjectives);
              const labels = catalog?.objectives.filter(item => ids.has(item.Id))
                .map(item => [item.Code, item.Title].filter(Boolean).join(' — ')) ?? [];
              document.getElementById('summary-question-objectives').textContent = labels.join(', ') || 'Unassigned';
            }

            function showView(id) {
              if (preview) window.togglePreview();
              activeExamView = id;
              views.hidden = workspaceMode !== 'exam' || id === 'question-view';
              questionTabs.hidden = id !== 'question-view';
              caseView.hidden = id !== 'case-view';
              if (id !== 'question-view' && id !== 'case-view') examRoot.setAttribute('aria-current', 'true');
              else examRoot.removeAttribute('aria-current');
              refreshOrganizeActions();
              refreshSelectionProperties();
              for (const button of views.querySelectorAll('[data-view]')) {
                const active = button.dataset.view === id;
                button.setAttribute('aria-pressed', String(active));
                document.getElementById(button.dataset.view).hidden = !active;
              }
              refreshFormattingControls();
              selectImage(null);
            }

            function refreshFormattingControls() {
              const canEdit = workspaceMode !== 'welcome' && activeExamView === 'question-view' && !preview;
              floatFormatting.disabled = !canEdit || dockablePanes[4].hidden;
              for (const control of [linkButton, ...formatting, ...formatFields])
                control.disabled = !canEdit;
            }

            for (const button of views.querySelectorAll('[data-view]'))
              button.onclick = () => showView(button.dataset.view);

            const explorerMenu = document.getElementById('explorer-menu');
            let contextRow = null;
            function closeExplorerMenu(restoreFocus = false) {
              if (explorerMenu.hidden) return;
              explorerMenu.hidden = true;
              if (restoreFocus) contextRow?.focus();
              contextRow = null;
            }
            function openExplorerMenu(row, x, y) {
              contextRow = row;
              const isQuestion = row.matches('.tree-question');
              const isExam = row === examRoot;
              const isCase = row.matches('summary') && !!row.parentElement.dataset.case;
              const setId = row.parentElement.dataset.set;
              for (const button of explorerMenu.querySelectorAll('[data-context]')) {
                const action = button.dataset.context;
                button.hidden = isCase ? !['delete-case', 'properties'].includes(action) :
                  isQuestion ? action.endsWith('-set') || action === 'delete-case' :
                  isExam ? action !== 'paste-set' : !['paste', 'copy-set', 'paste-set', 'delete-set'].includes(action);
                button.disabled = action === 'paste' ? !canPasteQuestion || !setId :
                  action === 'copy-set' ? !setId : action === 'delete-set' && (!setId || practiceSetNames.size <= 1);
              }
              explorerMenu.hidden = false;
              explorerMenu.style.left = Math.max(0, Math.min(x, innerWidth - explorerMenu.offsetWidth)) + 'px';
              explorerMenu.style.top = Math.max(0, Math.min(y, innerHeight - explorerMenu.offsetHeight)) + 'px';
              explorerMenu.querySelector('button:not([hidden]):not(:disabled)')?.focus();
            }
            const explorer = document.getElementById('explorer');
            const contextSelector = '.tree-question, #practice-set-tree summary, #exam-root';
            explorer.addEventListener('contextmenu', event => {
              const row = event.target.closest(contextSelector);
              if (!row) return;
              event.preventDefault();
              openExplorerMenu(row, event.clientX, event.clientY);
            });
            explorer.addEventListener('keydown', event => {
              const row = event.target.closest(contextSelector);
              if (!row || !(event.key === 'ContextMenu' || (event.shiftKey && event.key === 'F10'))) return;
              event.preventDefault();
              const box = row.getBoundingClientRect();
              openExplorerMenu(row, box.left, box.bottom);
            });
            document.addEventListener('pointerdown', event => {
              if (!explorerMenu.contains(event.target)) closeExplorerMenu();
            });
            document.addEventListener('keydown', event => {
              if (event.key === 'Escape' && !explorerMenu.hidden) {
                event.preventDefault();
                closeExplorerMenu(true);
              }
            });
            explorerMenu.addEventListener('click', event => {
              const action = event.target.closest('[data-context]')?.dataset.context;
              if (!action || !contextRow) return;
              const row = contextRow;
              const number = Number(row.dataset.number) || null;
              const setId = row.parentElement.dataset.set ?? null;
              closeExplorerMenu(true);
              if (action === 'properties') row.click();
              else if (action === 'delete-case') deleteCaseStudy(row.parentElement.dataset.case);
              else organize(action, number, setId);
            });

            document.getElementById('new-window').onclick = () => {
              window.location.href = 'https://certexam.invalid/new-window';
            };
            window.practiceSetCopied = () => {
              status.textContent = 'Practice set copied. Paste it from the destination exam’s Explorer.';
            };

            let draggedQuestion = null;
            let dropRow = null;
            function clearDropMarker() {
              if (dropRow) delete dropRow.dataset.drop;
              dropRow = null;
            }
            function getDropRow(event) {
              const row = event.target.closest('.tree-question');
              if (!draggedQuestion || !row || row === draggedQuestion || row.parentElement !== draggedQuestion.parentElement)
                return null;
              const source = catalogQuestions[Number(draggedQuestion.dataset.number) - 1];
              const target = catalogQuestions[Number(row.dataset.number) - 1];
              return (source.caseStudyId ?? '') === (target.caseStudyId ?? '') && source.set === target.set ? row : null;
            }
            function dropPosition(row, y) {
              const bounds = row.getBoundingClientRect();
              return y < bounds.top + bounds.height / 2 ? 'before' : 'after';
            }
            tree.addEventListener('dragstart', event => {
              draggedQuestion = event.target.closest('.tree-question');
              if (!draggedQuestion) return;
              event.dataTransfer.effectAllowed = 'move';
              event.dataTransfer.setData('text/plain', draggedQuestion.dataset.number);
            });
            tree.addEventListener('dragover', event => {
              const row = getDropRow(event);
              clearDropMarker();
              if (!row) return;
              event.preventDefault();
              event.dataTransfer.dropEffect = 'move';
              dropRow = row;
              row.dataset.drop = dropPosition(row, event.clientY);
            });
            tree.addEventListener('dragleave', clearDropMarker);
            tree.addEventListener('dragend', () => {
              clearDropMarker();
              draggedQuestion = null;
            });
            tree.addEventListener('drop', event => {
              const row = getDropRow(event);
              clearDropMarker();
              if (!row) return;
              event.preventDefault();
              const source = draggedQuestion.dataset.number;
              draggedQuestion = null;
              sendExamAction('organize/reorder/' + source + '/' + row.dataset.number + '/' + dropPosition(row, event.clientY));
            });

            function selectPracticeSet(id) {
              selectedPracticeSet = practiceSetNames.has(id) ? id : null;
              for (const group of tree.children) {
                const summary = group.querySelector('summary');
                if (selectedPracticeSet && group.dataset.set === selectedPracticeSet)
                  summary.setAttribute('aria-current', 'true');
                else summary.removeAttribute('aria-current');
              }
              const title = practiceSetNames.get(selectedPracticeSet);
              addQuestion.title = title ? 'Add question to ' + title : '';
              refreshOrganizeActions();
            }

            function setupWorkspace(workspace, number) {
              search.value = '';
              tree.replaceChildren();
              const groups = new Map();
              practiceSetNames = new Map((workspace.sets ?? []).map(set => [set.Id, set.Title]));
              for (const set of workspace.sets ?? []) groups.set(set.Id, [set.Title, []]);
              studies = new Map((workspace.caseStudies ?? []).map(study => [study.id, study]));
              const caseGroups = new Map([...studies].map(([id, study]) => [id, [study.title || 'Case Study', []]]));
              const other = ['Other questions', []];
              workspace.questions.forEach((question, index) =>
                (caseGroups.get(question.caseStudyId) ?? groups.get(question.set) ?? other)[1]
                  .push({name: question.name || 'Question ' + (index + 1), number: index + 1}));
              const branches = [
                ...[...groups].map(([id, group]) => [id, group, false]),
                ...[...caseGroups].map(([id, group]) => [id, group, true]),
                [null, other, false]
              ];
              for (const [id, [title, questions], isCase] of branches) {
                if (!id && !questions.length) continue;
                const group = document.createElement('details');
                if (id) group.dataset[isCase ? 'case' : 'set'] = id;
                const summary = document.createElement('summary');
                summary.textContent = title + ' (' + questions.length + ')';
                summary.onclick = event => {
                  if (!isCase) {
                    selectPracticeSet(id);
                    if (activeExamView === 'case-view' ||
                        (activeExamView === 'question-view' && selectedQuestion?.caseStudy))
                      showView('exam-properties');
                  } else {
                    event.preventDefault();
                    sendExamAction('case/select/' + encodeURIComponent(id));
                  }
                };
                group.append(summary);
                group.open = questions.some(question => question.number === number);
                for (const question of questions) {
                  const button = document.createElement('button');
                  button.type = 'button';
                  button.className = 'tree-question';
                  button.draggable = true;
                  button.dataset.number = question.number;
                  button.textContent = question.name;
                  button.onclick = () => {
                    if (question.number === Number(examNavigation.dataset.questionNumber)) {
                      selectPracticeSet(isCase ? null : id);
                      showView('question-view');
                    }
                    else sendExamAction('exam-question/' + question.number);
                  };
                  group.append(button);
                }
                tree.append(group);
              }
              catalog = {sections: workspace.sections ?? [], objectives: workspace.objectives ?? []};
              catalogQuestions = workspace.questions;
              document.getElementById('summary-question-count').textContent = workspace.questions.length;
              renderSections();
              for (const field of propertyFields) {
                if (field.type === 'checkbox') field.checked = workspace.showDescription;
                else if (field.dataset.property === 'ExamTemplate') {
                  field.value = workspace.template ?? 'automatic';
                  if (!field.value) field.value = 'automatic';
                }
                else field.value = workspace.properties[field.dataset.property] ?? '';
              }
              refreshPropertySummary();
            }

            let catalog = null;
            let catalogQuestions = [];
            let catalogDraft = null;
            let selectedSection = null;
            let selectedObjective = null;
            const catalogDialog = document.getElementById('catalog-dialog');
            const catalogTree = document.getElementById('catalog-tree');
            const catalogSection = document.getElementById('catalog-section');
            const catalogCode = document.getElementById('catalog-code');
            const catalogDescription = document.getElementById('catalog-description');
            const catalogStatus = document.getElementById('catalog-status');
            const belongsTo = (objective, section) => objective.SectionId
              ? objective.SectionId === section.Id : objective.Section === section.Title;

            function renderSections() {
              document.getElementById('summary-objective-count').textContent = catalog.objectives.length;
              refreshSelectionProperties();
              const table = document.querySelector('#exam-sections tbody');
              table.replaceChildren();
              for (const section of catalog.sections) {
                const ids = new Set(catalog.objectives.filter(item => belongsTo(item, section)).map(item => item.Id));
                const row = table.insertRow();
                row.insertCell().textContent = section.Title;
                row.insertCell().textContent = catalogQuestions.filter(q => q.objectives?.some(id => ids.has(id))).length;
              }
              if (!table.rows.length) {
                const cell = table.insertRow().insertCell();
                cell.colSpan = 2;
                cell.textContent = 'No sections in this exam.';
              }
            }

            function renderCatalog() {
              catalogTree.replaceChildren();
              const addRow = (text, section, objective) => {
                const row = document.createElement('button');
                row.type = 'button';
                row.textContent = text;
                if (objective) row.className = 'objective-row';
                if (section === selectedSection && objective === selectedObjective) row.setAttribute('aria-current', 'true');
                row.onclick = () => selectCatalogEntry(section, objective);
                catalogTree.append(row);
              };
              for (const section of catalogDraft.sections) {
                addRow(section.Title, section, null);
                for (const objective of catalogDraft.objectives.filter(item => belongsTo(item, section)))
                  addRow([objective.Code, objective.Title].filter(Boolean).join(' — '), section, objective);
              }
              if (!catalogTree.children.length) catalogTree.textContent = 'Add a section to begin.';
              document.getElementById('rename-section').disabled = !selectedSection;
              document.getElementById('add-objective').disabled = !selectedSection;
              document.getElementById('update-objective').disabled = !selectedObjective;
              document.getElementById('delete-objective').disabled = !selectedObjective;
            }

            function selectCatalogEntry(section, objective = null) {
              selectedSection = section;
              selectedObjective = objective;
              catalogSection.value = section?.Title ?? '';
              catalogCode.value = objective?.Code ?? '';
              catalogDescription.value = objective?.Title ?? '';
              catalogStatus.textContent = '';
              renderCatalog();
            }

            const catalogId = () => Array.from(crypto.getRandomValues(new Uint8Array(16)),
              value => value.toString(16).padStart(2, '0')).join('');

            document.getElementById('manage-catalog').onclick = () => {
              catalogDraft = JSON.parse(JSON.stringify(catalog));
              selectCatalogEntry(catalogDraft.sections[0] ?? null);
              catalogDialog.showModal();
            };

            function editSection(rename) {
              const title = catalogSection.value.trim();
              if (!title || catalogDraft.sections.some(item =>
                  (!rename || item !== selectedSection) && item.Title.toLowerCase() === title.toLowerCase())) {
                catalogStatus.textContent = 'Enter a unique section name.';
                return;
              }
              if (rename && selectedSection) {
                for (const objective of catalogDraft.objectives.filter(item => belongsTo(item, selectedSection)))
                  objective.Section = title;
                selectedSection.Title = title;
                selectCatalogEntry(selectedSection, selectedObjective);
              } else {
                const section = {Id: catalogId(), Title: title};
                catalogDraft.sections.push(section);
                selectCatalogEntry(section);
              }
            }
            document.getElementById('add-section').onclick = () => editSection(false);
            document.getElementById('rename-section').onclick = () => editSection(true);

            function editObjective(update) {
              if (!selectedSection) return;
              const code = catalogCode.value.trim();
              const title = catalogDescription.value.trim();
              if (!title) {
                catalogStatus.textContent = 'Enter an objective description.';
                return;
              }
              if (code && catalogDraft.objectives.some(item => (!update || item !== selectedObjective) &&
                  belongsTo(item, selectedSection) && item.Code?.toLowerCase() === code.toLowerCase())) {
                catalogStatus.textContent = 'This objective code is already used in the selected section.';
                return;
              }
              const objective = update ? selectedObjective : {Id: catalogId()};
              Object.assign(objective, {Section: selectedSection.Title, Code: code, Title: title});
              if (!update) catalogDraft.objectives.push(objective);
              selectCatalogEntry(selectedSection, objective);
            }
            document.getElementById('add-objective').onclick = () => editObjective(false);
            document.getElementById('update-objective').onclick = () => editObjective(true);
            document.getElementById('delete-objective').onclick = () => {
              if (!selectedObjective || !window.confirm('Delete this objective and remove its question assignments?')) return;
              catalogDraft.objectives.splice(catalogDraft.objectives.indexOf(selectedObjective), 1);
              selectCatalogEntry(selectedSection);
            };
            document.getElementById('save-catalog').onclick = () => {
              catalog = catalogDraft;
              examChanged = true;
              renderSections();
              catalogDialog.close();
              if (!answers.hidden) {
                const retained = new Set(catalog.objectives.map(objective => objective.Id));
                assignedObjectives = assignedObjectives.filter(id => retained.has(id));
                renderObjectiveOptions();
              }
              status.textContent = 'Catalog updated. Save an exam copy to keep these changes.';
            };
            document.getElementById('cancel-catalog').onclick = () => catalogDialog.close();

            search.oninput = () => {
              const query = search.value.trim().toLowerCase();
              if (query) setExamExpanded(true);
              for (const group of tree.children) {
                let found = false;
                for (const button of group.querySelectorAll('.tree-question')) {
                  button.hidden = !!query && !button.textContent.toLowerCase().includes(query) && button.dataset.number !== query;
                  found ||= !button.hidden;
                }
                group.hidden = !!query && !found;
                if (query && found) group.open = true;
              }
            };

            const mainTemplate = document.getElementById('exam-template');
            const sideTemplate = document.getElementById('summary-exam-template');
            sideTemplate.replaceChildren(...Array.from(mainTemplate.options, option => option.cloneNode(true)));
            sideTemplate.addEventListener('change', () => {
              mainTemplate.value = sideTemplate.value;
              mainTemplate.dispatchEvent(new Event('input', {bubbles: true}));
            });

            function refreshPropertySummary() {
              document.getElementById('summary-exam-name').textContent =
                document.querySelector('[data-property="Name"]').value || 'Untitled Exam';
              examRoot.textContent = document.getElementById('summary-exam-name').textContent;
              sideTemplate.value = mainTemplate.value;
            }

            for (const field of propertyFields) field.addEventListener('input', () => {
              examChanged = true;
              refreshPropertySummary();
            });

            function canReplaceDraft(message = 'Replace the current draft and discard unsaved changes?') {
              return !hasUnsavedChanges() || window.confirm(message);
            }

            function hasUnsavedChanges() {
              return dirty || (workspaceMode === 'exam' && (examChanged ||
                (!answers.hidden && readAnswers() !== answerBaseline) ||
                examBaseline.some((html, index) => html !== editors[index].innerHTML)));
            }

            const closeDraftDialog = document.getElementById('close-draft-dialog');
            const closeRoute = 'https://certexam.invalid/draft-close/';
            window.requestDraftClose = () => {
              if (!hasUnsavedChanges()) {
                window.location.href = closeRoute + 'approve';
                return;
              }
              closeDraftDialog.returnValue = '';
              closeDraftDialog.showModal();
            };
            closeDraftDialog.addEventListener('close', () => {
              if (closeDraftDialog.returnValue === 'save') {
                if (workspaceMode === 'exam') {
                  if (!sendExamAction('save-before-close')) window.location.href = closeRoute + 'cancel';
                } else window.location.href = closeRoute + 'save-html';
              } else {
                window.location.href = closeRoute + (closeDraftDialog.returnValue === 'discard' ? 'approve' : 'cancel');
              }
            });

            let publishedTitle = null;
            let titleUpdatePending = false;
            function scheduleDraftTitle() {
              if (titleUpdatePending) return;
              titleUpdatePending = true;
              setTimeout(() => {
                titleUpdatePending = false;
                const examTitle = document.querySelector('[data-property="Title"]')?.value.trim() ||
                  document.getElementById('exam-title').textContent || 'Untitled Exam';
                const title = workspaceMode === 'exam'
                  ? examTitle + (hasUnsavedChanges() ? '*' : '') + ' \u2014 CertExam Studio'
                  : 'CertExam Studio';
                if (title === publishedTitle) return;
                publishedTitle = title;
                window.location.href = 'https://certexam.invalid/draft-title/' + encodeURIComponent(title);
              }, 75);
            }

            let autosaveTimer = 0;
            let autosaveConfig = {enabled: false, minutes: 5};
            let recoveryState = null;
            let pendingRecoveryState = null;
            const autosaveDialog = document.getElementById('autosave-dialog');
            const autosaveForm = document.getElementById('autosave-form');

            function configureAutosave(enabled, minutes) {
              window.clearInterval(autosaveTimer);
              autosaveConfig = {enabled, minutes};
              if (enabled) autosaveTimer = window.setInterval(() => {
                if (workspaceMode === 'exam' && !document.querySelector('dialog[open]') &&
                    hasUnsavedChanges())
                  sendExamAction('autosave');
              }, minutes * 60000);
            }

            document.getElementById('autosave-settings').onclick = () => {
              autosaveForm.elements.enabled.checked = autosaveConfig.enabled;
              autosaveForm.elements.minutes.value = autosaveConfig.minutes;
              autosaveDialog.showModal();
            };
            document.getElementById('cancel-autosave').onclick = () => autosaveDialog.close();
            autosaveForm.addEventListener('submit', event => {
              event.preventDefault();
              const enabled = autosaveForm.elements.enabled.checked;
              const minutes = autosaveForm.elements.minutes.valueAsNumber;
              configureAutosave(enabled, minutes);
              autosaveDialog.close();
              window.location.href = 'https://certexam.invalid/autosave-settings/' + (enabled ? 1 : 0) + '/' + minutes;
            });
            document.getElementById('open-recovery').onclick = () => {
              if (canReplaceDraft()) window.location.href = 'https://certexam.invalid/open-recovery';
            };
            window.examAutosaved = error => {
              if (!error) recoveryState = pendingRecoveryState;
              pendingRecoveryState = null;
              status.textContent = error ? 'Auto Save could not create a recovery copy. ' + error :
                'Recovery copy saved at ' + new Date().toLocaleTimeString() + '.';
            };

            function sendExamAction(path, setId = selectedPracticeSet) {
              editors.forEach((field, index) => {
                const changed = field.innerHTML !== examBaseline[index];
                field.dataset.examChanged = String(changed);
                examChanged ||= changed;
              });
              if (propertyFields.some(field => !field.validity.valid)) {
                if (path === 'autosave') return;
                showView('exam-properties');
                propertyFields.find(field => !field.validity.valid).reportValidity();
                return;
              }
              if (!answers.hidden && !complexityField.validity.valid) {
                if (path === 'autosave') return;
                if (preview) window.togglePreview();
                showView('question-view');
                complexityField.reportValidity();
                return;
              }
              const draftAnswers = answers.hidden ? '' : readAnswers();
              const changedAnswers = draftAnswers !== answerBaseline;
              examNavigation.dataset.examAnswers = changedAnswers ? draftAnswers : '';
              examNavigation.dataset.practiceSet = setId ?? '';
              examNavigation.dataset.hotspotDraft = selectedQuestion?.hotspotChanged ? JSON.stringify({
                MultipleTargets: selectedQuestion.hotspot.MultipleTargets, Regions: selectedQuestion.hotspot.Regions,
                Background: selectedQuestion.hotspotBackgroundChanged ? selectedQuestion.hotspot.Background : undefined,
                Width: selectedQuestion.hotspot.Width, Height: selectedQuestion.hotspot.Height
              }) : '';
              const placement = selectedQuestion?.selectPlace;
              examNavigation.dataset.placementDraft = selectedQuestion?.placementChanged ? JSON.stringify({
                Objects: placement.Objects, Width: placement.Width, Height: placement.Height,
                Background: selectedQuestion.placementBackgroundChanged ? placement.Background : undefined
              }) : '';
              examChanged ||= changedAnswers;
              examNavigation.dataset.examCatalog = catalog ? JSON.stringify(catalog) : '';
              const study = studies.get(activeCaseId);
              examNavigation.dataset.caseDraft = study ? JSON.stringify({
                Id: activeCaseId, Title: study.title ?? '', Scenario: study.scenario ?? ''
              }) : '';
              examNavigation.dataset.examProperties = JSON.stringify(Object.fromEntries(propertyFields.map(field =>
                [field.dataset.property, field.type === 'checkbox' ? field.checked : field.value])));
              if (path === 'autosave') {
                const current = JSON.stringify([examNavigation.dataset.questionNumber, ...editors.map(field => field.innerHTML),
                  draftAnswers, examNavigation.dataset.examProperties, examNavigation.dataset.examCatalog,
                  examNavigation.dataset.caseDraft, examNavigation.dataset.hotspotDraft, examNavigation.dataset.placementDraft]);
                if (current === recoveryState || pendingRecoveryState !== null) return;
                pendingRecoveryState = current;
              }
              window.location.href = 'https://certexam.invalid/' + path;
              return true;
            }

            document.getElementById('open-exam').onclick = () => {
              if (canReplaceDraft()) window.location.href = 'https://certexam.invalid/open-exam';
            };
            const closeExamButton = document.getElementById('close-exam');
            closeExamButton.onclick = () => window.location.href = 'https://certexam.invalid/close-exam';
            document.getElementById('exit-application').onclick = () =>
              window.location.href = 'https://certexam.invalid/exit';
            const importPbqs = document.getElementById('import-pbqs');
            importPbqs.onclick = () => sendExamAction('import-pbqs');
            window.showImportResult = message => { status.textContent = message; };
            saveExam.onclick = () => sendExamAction('save-exam');
            saveExamAs.onclick = () => sendExamAction('save-exam-as');
            const printDialog = document.getElementById('print-options-dialog');
            const printForm = document.getElementById('print-options-form');
            const printSources = document.getElementById('print-sources');
            printExam.onclick = () => {
              printForm.reset();
              printForm.elements.SelectedOnly.disabled = !selectedQuestion || activeExamView !== 'question-view';
              printSources.replaceChildren();
              function addSource(name, id, title) {
                const label = document.createElement('label');
                const check = document.createElement('input');
                check.type = 'checkbox';
                check.name = name;
                check.value = id;
                check.checked = true;
                label.append(check, document.createTextNode(' ' + title));
                printSources.append(label);
              }
              for (const [id, title] of practiceSetNames) addSource('Sets', id, title);
              if (catalogQuestions.some(question => !question.set && !question.caseStudy)) addSource('Sets', '', 'Other questions');
              for (const [id, study] of studies) addSource('Cases', id, 'Case study: ' + study.title);
              printDialog.showModal();
            };
            document.getElementById('cancel-print-options').onclick = () => printDialog.close();
            printForm.addEventListener('submit', event => {
              event.preventDefault();
              const values = new FormData(printForm);
              const options = {Sets: values.getAll('Sets'), Cases: values.getAll('Cases'), Footer: values.get('Footer')};
              for (const flag of ['SelectedOnly','Properties','Description','Sections','Exhibits','Answers','Explanations'])
                options[flag] = values.has(flag);
              examNavigation.dataset.printOptions = JSON.stringify(options);
              printDialog.close();
              sendExamAction('print-exam');
            });
            const fileShortcuts = {
              KeyN: 'new-exam', KeyO: 'open-exam', KeyW: 'close-exam', KeyP: 'print-exam',
              KeyS: 'save-exam', 'Shift+KeyS': 'save-exam-as', 'Shift+KeyL': 'reset-pane-layout'
            };
            window.runFileShortcut = key => {
              const command = document.getElementById(fileShortcuts[key]);
              if (command && !document.querySelector('dialog[open]')) command.click();
            };
            document.addEventListener('keydown', event => {
              if (!(event.ctrlKey || event.metaKey) || event.altKey) return;
              const key = (event.shiftKey ? 'Shift+' : '') + event.code;
              if (!Object.hasOwn(fileShortcuts, key)) return;
              event.preventDefault();
              if (!event.repeat) window.runFileShortcut(key);
            });
            window.showRecentExams = paths => {
              const list = document.getElementById('recent-exams');
              const heading = list.firstElementChild;
              list.replaceChildren(heading);
              if (!paths.length) {
                const empty = document.createElement('button');
                empty.disabled = true;
                empty.textContent = 'No recent exams';
                list.append(empty);
              }
              for (const path of paths) {
                const entry = document.createElement('button');
                entry.type = 'button';
                entry.textContent = path.replaceAll(String.fromCharCode(92), '/').split('/').pop();
                entry.title = path;
                entry.onclick = () => {
                  if (canReplaceDraft()) window.location.href = 'https://certexam.invalid/recent-exam/' + encodeURIComponent(path);
                };
                list.append(entry);
              }
            };
            let questionNumbersInBranch = [];
            examNavigation.addEventListener('submit', event => {
              event.preventDefault();
              const target = questionNumbersInBranch[examNumber.valueAsNumber - 1];
              if (examNumber.validity.valid && target && target !== Number(examNavigation.dataset.questionNumber))
                sendExamAction('exam-question/' + target);
            });

            function showWorkspace(mode, count, number) {
              closeExplorerMenu();
              workspaceMode = mode;
              examRootRow.hidden = mode !== 'exam';
              document.getElementById('welcome').hidden = mode !== 'welcome';
              document.getElementById('save').disabled = mode !== 'html';
              saveExam.disabled = saveExamAs.disabled = addQuestion.disabled = addPracticeSet.disabled = addCase.disabled = mode !== 'exam';
              importPbqs.disabled = closeExamButton.disabled = mode !== 'exam';
              previewButton.disabled = mode === 'welcome' || (mode === 'exam' && number === 0);
              printExam.disabled = mode !== 'exam' || count === 0;
              search.disabled = document.getElementById('find-next').disabled = count === 0;
              document.getElementById('status-question-count').textContent = 'Questions: ' + count;
              for (const action of document.querySelectorAll('[data-action]'))
                action.disabled = document.getElementById(action.dataset.action).disabled;
              for (const action of document.querySelectorAll('[data-exam-view]'))
                action.disabled = mode !== 'exam' || (action.dataset.examView === 'question-view' && !number);
            }

            for (const menu of document.querySelectorAll('.menu-bar details')) {
              menu.addEventListener('toggle', () => {
                if (!menu.open) return;
                for (const other of document.querySelectorAll('.menu-bar details[open]'))
                  if (other !== menu) other.open = false;
              });
            }
            document.addEventListener('click', event => {
              if (!event.target.closest('.menu-bar') || event.target.closest('.menu-items button'))
                for (const menu of document.querySelectorAll('.menu-bar details[open]')) menu.open = false;
            });
            for (const action of document.querySelectorAll('[data-action]'))
              action.onclick = () => document.getElementById(action.dataset.action).click();
            for (const action of document.querySelectorAll('[data-exam-view]'))
              action.onclick = () => showView(action.dataset.examView);
            document.getElementById('find-next').onclick = () => {
              const matches = [...tree.querySelectorAll('.tree-question:not([hidden])')];
              if (!matches.length) { status.textContent = 'No matching questions.'; return; }
              const current = matches.findIndex(item => item.hasAttribute('aria-current'));
              matches[(current + 1) % matches.length].click();
            };
            search.addEventListener('keydown', event => {
              if (event.key === 'Enter') document.getElementById('find-next').click();
            });

            window.showExamQuestion = ({title, number, count, html, newExam, created, workspace, choices, hotspot, selectPlace, caseStudy, answerType, addedSetId, addedSetTitle, canPaste, selectedCaseStudy}) => {
              showWorkspace('exam', count, number);
              if (newExam) setExamExpanded(true);
              if (workspace) {
                recoveryState = pendingRecoveryState = null;
                setupWorkspace(workspace, number);
              }
              activeCaseId = null;
              selectPracticeSet(addedSetId ?? catalogQuestions[number - 1]?.set ?? practiceSetNames.keys().next().value);
              if (addedSetId) {
                for (const group of tree.children)
                  if (group.dataset.set === addedSetId) group.open = true;
              }
              selectedQuestion = number ? {number, caseStudy, answerType, hotspot, selectPlace} : null;
              editHotspot.hidden = !selectedQuestion?.hotspot;
              editPlacement.hidden = !selectedQuestion?.selectPlace;
              canPasteQuestion = !!canPaste;
              refreshOrganizeActions();
              showView(number ? 'question-view' : 'exam-properties');
              for (const item of tree.querySelectorAll('.tree-question')) {
                if (Number(item.dataset.number) === number) {
                  item.setAttribute('aria-current', 'true');
                  if (!search.value) item.parentElement.open = true;
                } else item.removeAttribute('aria-current');
              }
              if (newExam) examChanged = !!created;
              else if (workspace) examChanged = true;
              window.openDocument(html);
              examBaseline = editors.map(field => field.innerHTML);
              for (const field of editors) delete field.dataset.examChanged;
              examNavigation.dataset.questionNumber = number;
              document.getElementById('exam-title').textContent = title;
              const currentRow = tree.querySelector('.tree-question[aria-current]');
              questionNumbersInBranch = currentRow
                ? [...currentRow.parentElement.querySelectorAll('.tree-question')].map(row => Number(row.dataset.number))
                : [];
              document.getElementById('exam-count').textContent = 'of ' + questionNumbersInBranch.length;
              examNumber.max = questionNumbersInBranch.length;
              examNumber.value = questionNumbersInBranch.indexOf(number) + 1;
              examNavigation.hidden = number === 0;

              views.querySelector('[data-view="question-view"]').disabled = number === 0;
              showAnswers(choices);
              refreshSelectionProperties();
              if (selectedCaseStudy) renderCase(selectedCaseStudy);
              status.textContent = addedSetTitle ? addedSetTitle + ' added. Save an exam copy to keep it.' : 'Ready';
            };

            window.examSaved = closeAfterSave => {
              examChanged = false;
              dirty = false;
              examBaseline = editors.map(field => field.innerHTML);
              if (!answers.hidden) answerBaseline = readAnswers();
              status.textContent = 'Exam saved.';
              if (closeAfterSave) setTimeout(() => { window.location.href = closeRoute + 'approve'; }, 150);
            };

            window.closeExam = () => {
              window.openDocument('');
              showWorkspace('welcome', 0, 0);
              showView('');
              views.hidden = examNavigation.hidden = true;
              tree.replaceChildren();
              search.value = '';
              studies.clear();
              practiceSetNames.clear();
              catalog = null;
              catalogQuestions = [];
              activeCaseId = selectedQuestion = null;
              canPasteQuestion = examChanged = false;
              examBaseline = [];
              recoveryState = pendingRecoveryState = null;
              selectPracticeSet(null);
              showAnswers(null);
              refreshSelectionProperties();
              status.textContent = 'Ready';
            };

            window.openStandaloneDocument = html => {
              examNavigation.hidden = views.hidden = true;
              tree.replaceChildren();
              studies.clear();
              activeCaseId = null;
              search.value = '';
              showWorkspace('html', 0, 0);
              editHotspot.hidden = editPlacement.hidden = true;
              selectedQuestion = null;
              canPasteQuestion = false;
              refreshOrganizeActions();
              showView('question-view');
              showAnswers(null);
              examChanged = false;
              examBaseline = [];
              window.openDocument(html);
            };

            const studentPreview = document.getElementById('student-question-preview');
            const studentView = studentPreview.attachShadow({mode: 'open'});
            const authoringView = document.getElementById('question-authoring');
            studentView.addEventListener('click', openPreviewLink);

            function answerAreaImage(hotspot) {
              const background = typeof hotspot.Background === 'string' ? hotspot.Background : '';
              const mime = background.startsWith('iVBORw0KGgo') ? 'png'
                : background.startsWith('/9j/') ? 'jpeg'
                : background.startsWith('R0lGOD') ? 'gif'
                : background.startsWith('Qk') ? 'bmp' : null;
              if (!mime) return null;
              const image = document.createElement('img');
              image.alt = 'Hotspot answer area';
              image.src = 'data:image/' + mime + ';base64,' + background;
              return image;
            }

            const editHotspot = document.getElementById('edit-hotspot');
            const editPlacement = document.getElementById('edit-select-place');
            const placementTool = document.getElementById('placement-tool');
            const hotspotDialog = document.getElementById('hotspot-dialog');
            const hotspotBoard = document.getElementById('hotspot-editor-board');
            const hotspotList = document.getElementById('hotspot-region-list');
            const hotspotError = document.getElementById('hotspot-editor-error');
            const hotspotMultiple = document.getElementById('hotspot-multiple');
            const hotspotBackground = document.getElementById('hotspot-background');
            const hotspotApply = document.querySelector('#hotspot-form button[type=submit]');
            let hotspotDraft, hotspotDrag, editingPlacement;
            let selectedRegion, designTool, zoom, undo, redo;
            const placementControl = name => document.getElementById('placement-' + name);
            const scroller = document.getElementById('answer-area-scroller');

            function checkpoint() {
              if (!editingPlacement) return;
              // Keep the background by reference so region edits do not duplicate the image.
              undo.push({...hotspotDraft, Objects:structuredClone(hotspotDraft.Objects)});
              if (undo.length > 20) undo.shift();
              redo.length = 0;
            }

            function restorePlacement(from, to) {
              if (!from.length) return;
              to.push(hotspotDraft);
              hotspotDraft = from.pop();
              renderHotspotEditor();
            }

            function setSolutionTab(solution) {
              if (solution && placementTool.value !== 'assign') designTool = placementTool.value;
              placementTool.value = solution ? 'assign' : designTool;
              placementControl('design').setAttribute('aria-selected', String(!solution));
              placementControl('solution').setAttribute('aria-selected', String(solution));
              placementControl('size').hidden = placementControl('kind').hidden = hotspotBackground.closest('label').hidden = solution;
              document.getElementById('answer-area-instructions').textContent = solution
                ? 'Drag reusable sources to their correct targets.'
                : 'Draw source and target rectangles, or select a region to move or resize it.';
              renderHotspotEditor();
            }

            placementControl('design').onclick = () => setSolutionTab(false);
            placementControl('solution').onclick = () => setSolutionTab(true);
            placementControl('undo').onclick = () => restorePlacement(undo, redo);
            placementControl('redo').onclick = () => restorePlacement(redo, undo);
            placementControl('in').onclick = () => { zoom = Math.min(8, placementScale() * 1.25); sizePlacement(); };
            placementControl('out').onclick = () => { zoom = Math.max(.1, placementScale() / 1.25); sizePlacement(); };
            placementControl('actual').onclick = () => { zoom = 1; sizePlacement(); };
            placementControl('resize').onclick = () => {
              const width = placementControl('width').valueAsNumber;
              const height = placementControl('height').valueAsNumber;
              if (!Number.isFinite(width) || !Number.isFinite(height) || width < 3 || height < 3) return;
              resizePlacementCanvas(width, height);
            };
            function resizePlacementCanvas(width, height) {
              if (width === hotspotDraft.Width && height === hotspotDraft.Height) { sizePlacement(); return; }
              checkpoint();
              const xScale = width / hotspotDraft.Width;
              const yScale = height / hotspotDraft.Height;
              for (const region of areaObjects()) {
                region.X *= xScale; region.Width *= xScale;
                region.Y *= yScale; region.Height *= yScale;
              }
              hotspotDraft.Width = width;
              hotspotDraft.Height = height;
              renderHotspotEditor();
            }
            placementControl('fit').onclick = () => { zoom = null; sizePlacement(); };
            const designerCandidate = document.getElementById('designer-candidate');
            const designerCandidateView = document.getElementById('designer-candidate-content').attachShadow({mode:'open'});
            placementControl('preview').onclick = () => {
              const template = document.getElementById('student-question-template');
              designerCandidateView.replaceChildren(template.content.querySelector('style').cloneNode(true));
              const fieldset = document.createElement('fieldset');
              fieldset.append(document.createElement('legend'));
              designerCandidateView.append(fieldset);
              renderSelectPlace(fieldset, hotspotDraft);
              designerCandidate.showModal();
            };
            designerCandidate.onclose = () => designerCandidateView.replaceChildren();
            function placementScale() {
              return zoom ?? Math.max(.05, Math.min(1, (scroller.clientWidth - 16) / hotspotDraft.Width,
                (scroller.clientHeight - 16) / hotspotDraft.Height));
            }
            function sizePlacement() {
              const scale = editingPlacement ? placementScale() : 1;
              hotspotBoard.style.width = hotspotDraft.Width * scale + 'px';
              hotspotBoard.style.maxWidth = editingPlacement ? 'none' : '';
              hotspotBoard.style.aspectRatio = hotspotDraft.Width + ' / ' + hotspotDraft.Height;
              if (editingPlacement) placementControl('scale').textContent =
                Math.round(scale * 100) + '% | ' + hotspotDraft.Width + ' x ' + hotspotDraft.Height;
            }
            new ResizeObserver(() => {
              if (editingPlacement && hotspotDialog.open && zoom === null && !hotspotDrag) sizePlacement();
            }).observe(scroller);

            function removeRegion(region) {
              checkpoint();
              areaObjects().splice(areaObjects().indexOf(region), 1);
              if (editingPlacement && !region.IsTarget)
                for (const target of areaObjects()) if (target.CorrectSourceId === region.Id) target.CorrectSourceId = null;
              if (selectedRegion === region.Id) selectedRegion = null;
              renderHotspotEditor();
            }
            placementControl('delete').onclick = () => {
              const region = areaObjects().find(item => item.Id === selectedRegion);
              if (region) removeRegion(region);
            };
            const areaObjects = () => editingPlacement ? hotspotDraft.Objects : hotspotDraft.Regions;

            hotspotBackground.onchange = async () => {
              const file = hotspotBackground.files[0];
              if (!file) return;
              const draft = hotspotDraft;
              hotspotError.hidden = true;
              hotspotApply.disabled = hotspotBackground.disabled = true;
              try {
                if (file.size > 4 * 1024 * 1024) throw Error('Choose an image of 4 MB or less.');
                const reader = new FileReader();
                const encoded = await new Promise((resolve, reject) => {
                  reader.onload = () => resolve(reader.result.split(',')[1]);
                  reader.onerror = () => reject(Error('The image could not be read.'));
                  reader.readAsDataURL(file);
                });
                const image = answerAreaImage({Background: encoded});
                if (!image) throw Error('Choose a PNG, JPEG, GIF, or BMP image.');
                await image.decode();
                if (draft !== hotspotDraft || !hotspotDialog.open) return;
                checkpoint();
                draft.Background = encoded;
                if (!areaObjects().length) {
                  draft.Width = image.naturalWidth;
                  draft.Height = image.naturalHeight;
                }
                renderHotspotEditor();
              } catch (error) {
                if (draft === hotspotDraft && hotspotDialog.open) {
                  hotspotError.textContent = error.message || 'The image could not be loaded.';
                  hotspotError.hidden = false;
                }
              } finally {
                if (draft === hotspotDraft) {
                  hotspotBackground.value = '';
                  hotspotApply.disabled = hotspotBackground.disabled = false;
                }
              }
            };

            function positionHotspotRect(element, region, width, height) {
              element.style.left = region.X / width * 100 + '%';
              element.style.top = region.Y / height * 100 + '%';
              element.style.width = region.Width / width * 100 + '%';
              element.style.height = region.Height / height * 100 + '%';
            }

            function renderHotspotEditor() {
              hotspotBoard.replaceChildren();
              hotspotList.replaceChildren();
              sizePlacement();
              if (editingPlacement) {
                placementControl('width').value = hotspotDraft.Width;
                placementControl('height').value = hotspotDraft.Height;
                placementControl('undo').disabled = !undo.length;
                placementControl('redo').disabled = !redo.length;
                placementControl('delete').disabled = placementTool.value === 'assign' ||
                  !areaObjects().some(item => item.Id === selectedRegion);
              }
              const image = answerAreaImage(hotspotDraft);
              if (image) hotspotBoard.append(image);
              if (editingPlacement && placementTool.value === 'image') {
                const frame = document.createElement('div');
                frame.id = 'placement-image-frame';
                if (image) {
                  for (const edge of ['nw','ne','sw','se']) {
                    const dot = document.createElement('span');
                    dot.className = 'resize-dot';
                    dot.style.left = edge.includes('w') ? '0%' : '100%';
                    dot.style.top = edge.includes('n') ? '0%' : '100%';
                    dot.style.cursor = edge + '-resize';
                    dot.onpointerdown = event => {
                      if (event.button !== 0 || hotspotDrag) return;
                      event.stopPropagation();
                      hotspotDrag = {id:event.pointerId, imageEdge:edge, x:event.clientX, y:event.clientY,
                        originalWidth:hotspotBoard.offsetWidth, originalHeight:hotspotBoard.offsetHeight};
                      hotspotBoard.setPointerCapture(event.pointerId);
                    };
                    frame.append(dot);
                  }
                }
                hotspotBoard.append(frame);
                hotspotList.hidden = true;
                return;
              }
              hotspotList.hidden = false;
              const assigning = editingPlacement && placementTool.value === 'assign';
              const transferType = 'application/x-certexam-author-source';
              areaObjects().forEach((region, index) => {
                const rect = document.createElement('div');
                rect.className = 'hotspot-editor-region';
                rect.textContent = editingPlacement ? (region.IsTarget ? 'T' : 'S') + (index + 1) : index + 1;
                if (editingPlacement) rect.style.borderColor = region.IsTarget ? '#bc3547' : '#3266b4';
                if (editingPlacement && placementTool.value === 'move') {
                  rect.style.pointerEvents = 'auto';
                  rect.style.cursor = 'move';
                  if (selectedRegion === region.Id) {
                    rect.dataset.active = '';
                    for (const edge of ['nw','n','ne','w','e','sw','s','se']) {
                      const dot = document.createElement('span');
                      dot.className = 'resize-dot';
                      dot.dataset.edge = edge;
                      dot.style.left = edge.includes('w') ? '0%' : edge.includes('e') ? '100%' : '50%';
                      dot.style.top = edge.includes('n') ? '0%' : edge.includes('s') ? '100%' : '50%';
                      dot.style.cursor = edge + '-resize';
                      rect.append(dot);
                    }
                  }
                  rect.onpointerdown = event => {
                    if (event.button !== 0 || hotspotDrag) return;
                    event.stopPropagation();
                    selectedRegion = region.Id;
                    hotspotDrag = {id:event.pointerId, start:hotspotPoint(event), rect, region,
                      original:{...region}, edge:event.target.dataset.edge};
                    hotspotBoard.setPointerCapture(event.pointerId);
                  };
                }
                rect.setAttribute('aria-hidden', 'true');
                rect.toggleAttribute('data-correct', region.IsCorrect === true);
                positionHotspotRect(rect, region, hotspotDraft.Width, hotspotDraft.Height);
                if (assigning) {
                  rect.style.pointerEvents = 'auto';
                  rect.style.cursor = region.IsTarget ? 'copy' : 'grab';
                  rect.title = region.Label || rect.textContent;
                  if (region.IsTarget) {
                    const mapped = areaObjects().find(item => !item.IsTarget && item.Id === region.CorrectSourceId);
                    if (mapped && image) {
                      rect.title += ': ' + (mapped.Label || 'Source');
                      const crop = document.createElement('span');
                      crop.className = 'editor-crop';
                      const fragment = image.cloneNode();
                      fragment.alt = '';
                      fragment.style.width = hotspotDraft.Width / mapped.Width * 100 + '%';
                      fragment.style.height = hotspotDraft.Height / mapped.Height * 100 + '%';
                      fragment.style.left = -mapped.X / mapped.Width * 100 + '%';
                      fragment.style.top = -mapped.Y / mapped.Height * 100 + '%';
                      crop.append(fragment);
                      rect.append(crop);
                    }
                    rect.ondragover = event => {
                      if (!event.dataTransfer.types.includes(transferType)) return;
                      event.preventDefault();
                      event.dataTransfer.dropEffect = 'copy';
                    };
                    rect.ondrop = event => {
                      event.preventDefault();
                      const id = event.dataTransfer.getData(transferType);
                      if (!areaObjects().some(item => !item.IsTarget && item.Id === id)) return;
                      checkpoint();
                      region.CorrectSourceId = id;
                      hotspotError.hidden = true;
                      renderHotspotEditor();
                    };
                  } else {
                    rect.draggable = true;
                    rect.ondragstart = event => {
                      event.dataTransfer.setData(transferType, region.Id);
                      event.dataTransfer.effectAllowed = 'copy';
                    };
                  }
                }
                hotspotBoard.append(rect);

                const row = document.createElement('li');
                const nameLabel = document.createElement('label');
                const name = document.createElement('input');
                name.value = region.Label ?? '';
                name.setAttribute('aria-label', 'Region ' + (index + 1) + ' label');
                name.onchange = () => {
                  if (name.value === region.Label) return;
                  checkpoint();
                  if (editingPlacement) {
                    placementControl('undo').disabled = !undo.length;
                    placementControl('redo').disabled = !redo.length;
                  }
                  region.Label = name.value;
                  if (editingPlacement && !region.IsTarget) {
                    for (const option of hotspotList.querySelectorAll('option'))
                      if (option.value === region.Id) option.textContent = name.value || 'Source';
                  }
                };
                nameLabel.append('Label', name);
                const correctLabel = document.createElement('label');
                const correct = document.createElement('input');
                correct.type = 'checkbox';
                correct.checked = region.IsCorrect === true;
                correct.setAttribute('aria-label', 'Region ' + (index + 1) + ' correct');
                correct.onchange = () => {
                  region.IsCorrect = correct.checked;
                  rect.toggleAttribute('data-correct', correct.checked);
                  hotspotError.hidden = true;
                };
                correctLabel.append(correct, 'Correct');
                const remove = document.createElement('button');
                remove.type = 'button';
                remove.textContent = 'Remove';
                remove.setAttribute('aria-label', 'Remove region ' + (index + 1));
                remove.onclick = () => removeRegion(region);
                if (editingPlacement && !assigning) {
                  const locate = document.createElement('button');
                  locate.type = 'button';
                  locate.textContent = region.IsTarget ? 'Target' : 'Source';
                  locate.setAttribute('aria-pressed', String(region.Id === selectedRegion));
                  locate.onclick = () => {
                    selectedRegion = region.Id;
                    placementTool.value = 'move';
                    renderHotspotEditor();
                  };
                  row.append(locate);
                }
                row.append(nameLabel);
                if (!editingPlacement) row.append(correctLabel);
                else if (region.IsTarget) {
                  const mapping = document.createElement('label');
                  const source = document.createElement('select');
                  source.add(new Option('Choose a source', ''));
                  for (const item of areaObjects().filter(item => !item.IsTarget))
                    source.add(new Option(item.Label || 'Source', item.Id));
                  source.value = region.CorrectSourceId || '';
                  source.onchange = () => { checkpoint(); region.CorrectSourceId = source.value || null; hotspotError.hidden = true; renderHotspotEditor(); };
                  mapping.append('Correct source', source);
                  row.append(mapping);
                }
                if (!assigning) row.append(remove);
                hotspotList.append(row);
              });
            }

            function openAnswerAreaEditor(placement) {
              editingPlacement = placement;
              hotspotDraft = JSON.parse(JSON.stringify(placement ? selectedQuestion.selectPlace : selectedQuestion.hotspot));
              hotspotDraft.Width ||= 900;
              hotspotDraft.Height ||= 550;
              if (placement) hotspotDraft.Objects ||= [];
              else hotspotDraft.Regions ||= [];
              document.getElementById('hotspot-editor-heading').textContent = placement ? 'Edit Select and Place' : 'Edit Hotspot';
              document.getElementById('answer-area-instructions').textContent = placement
                ? 'Draw source and target rectangles, then choose the correct source for each target.'
                : 'Drag a rectangle over each selectable area. Mark the correct regions below.';
              hotspotDialog.toggleAttribute('data-placement', placement);
              placementControl('tabs').hidden = placementControl('tools').hidden = !placement;
              placementControl('size').hidden = placementControl('kind').hidden = !placement;
              hotspotBackground.closest('label').hidden = false;
              designTool = 'move';
              placementTool.value = placement ? designTool : 'source';
              selectedRegion = zoom = null;
              undo = []; redo = [];
              placementControl('design').setAttribute('aria-selected', 'true');
              placementControl('solution').setAttribute('aria-selected', 'false');
              hotspotApply.textContent = placement ? 'Save PBQ' : 'Apply';
              hotspotMultiple.closest('label').hidden = placement;
              hotspotMultiple.checked = hotspotDraft.MultipleTargets === true;
              hotspotMultiple.onchange = () => { hotspotError.hidden = true; };
              hotspotApply.disabled = hotspotBackground.disabled = false;
              hotspotBackground.value = '';
              hotspotError.hidden = true;
              renderHotspotEditor();
              hotspotDialog.showModal();
              sizePlacement();
            }
            editHotspot.onclick = () => openAnswerAreaEditor(false);
            editPlacement.onclick = () => openAnswerAreaEditor(true);
            placementTool.onchange = renderHotspotEditor;

            function hotspotPoint(event) {
              const bounds = hotspotBoard.getBoundingClientRect();
              const x = Math.max(0, Math.min(1, (event.clientX - bounds.left) / bounds.width)) * hotspotDraft.Width;
              const y = Math.max(0, Math.min(1, (event.clientY - bounds.top) / bounds.height)) * hotspotDraft.Height;
              return {x, y};
            }

            function dragHotspotRect(event) {
              const point = hotspotPoint(event);
              const start = hotspotDrag.start;
              return {X: Math.min(start.x, point.x), Y: Math.min(start.y, point.y),
                Width: Math.abs(point.x - start.x), Height: Math.abs(point.y - start.y)};
            }

            hotspotBoard.onpointerdown = event => {
              if (event.button !== 0 || hotspotDrag || !hotspotDraft.Background || hotspotApply.disabled ||
                  (editingPlacement && ['assign','move','image'].includes(placementTool.value))) return;
              const rect = document.createElement('div');
              rect.className = 'hotspot-editor-region';
              hotspotBoard.append(rect);
              hotspotDrag = {id: event.pointerId, start: hotspotPoint(event), rect};
              hotspotBoard.setPointerCapture(event.pointerId);
            };
            hotspotBoard.onpointermove = event => {
              if (hotspotDrag?.id !== event.pointerId) return;
              if (hotspotDrag.imageEdge) {
                const {imageEdge, x, y, originalWidth, originalHeight} = hotspotDrag;
                const dx = (event.clientX - x) * (imageEdge.includes('w') ? -1 : 1);
                const dy = (event.clientY - y) * (imageEdge.includes('n') ? -1 : 1);
                const scale = 1 + (dx * originalWidth + dy * originalHeight) /
                  (originalWidth ** 2 + originalHeight ** 2);
                hotspotDrag.scale = Math.max(3 / Math.min(hotspotDraft.Width, hotspotDraft.Height), scale);
                hotspotBoard.style.width = originalWidth * hotspotDrag.scale + 'px';
                return;
              }
              let rect = dragHotspotRect(event);
              if (hotspotDrag.region) {
                const {original, edge, start} = hotspotDrag;
                const point = hotspotPoint(event);
                const dx = point.x - start.x, dy = point.y - start.y;
                const clamp = (value, min, max) => Math.max(min, Math.min(max, value));
                rect = {...original};
                if (!edge) {
                  rect.X = clamp(original.X + dx, 0, hotspotDraft.Width - original.Width);
                  rect.Y = clamp(original.Y + dy, 0, hotspotDraft.Height - original.Height);
                } else {
                  const right = original.X + original.Width, bottom = original.Y + original.Height;
                  if (edge.includes('w')) { rect.X = clamp(original.X + dx, 0, right - 3); rect.Width = right - rect.X; }
                  if (edge.includes('e')) rect.Width = clamp(original.Width + dx, 3, hotspotDraft.Width - original.X);
                  if (edge.includes('n')) { rect.Y = clamp(original.Y + dy, 0, bottom - 3); rect.Height = bottom - rect.Y; }
                  if (edge.includes('s')) rect.Height = clamp(original.Height + dy, 3, hotspotDraft.Height - original.Y);
                }
                hotspotDrag.next = rect;
              }
              positionHotspotRect(hotspotDrag.rect, rect, hotspotDraft.Width, hotspotDraft.Height);
            };
            hotspotBoard.onpointerup = event => {
              if (hotspotDrag?.id !== event.pointerId) return;
              if (hotspotDrag.imageEdge) {
                hotspotBoard.onpointermove(event);
                const scale = hotspotDrag.scale;
                hotspotDrag = null;
                resizePlacementCanvas(hotspotDraft.Width * scale, hotspotDraft.Height * scale);
                return;
              }
              if (hotspotDrag.region) {
                hotspotBoard.onpointermove(event);
                const {region, next} = hotspotDrag;
                hotspotDrag = null;
                if (['X','Y','Width','Height'].some(key => region[key] !== next[key])) {
                  checkpoint();
                  Object.assign(region, next);
                }
                renderHotspotEditor();
                return;
              }
              const region = dragHotspotRect(event);
              hotspotDrag.rect.remove();
              hotspotDrag = null;
              if (region.Width < 3 || region.Height < 3) return;
              const bytes = crypto.getRandomValues(new Uint8Array(16));
              region.Id = Array.from(bytes, byte => byte.toString(16).padStart(2, '0')).join('');
              if (editingPlacement) {
                region.IsTarget = placementTool.value === 'target';
                region.Label = (region.IsTarget ? 'Target ' : 'Source ') + (areaObjects().length + 1);
                region.CorrectSourceId = null;
              } else {
                region.Label = 'Area ' + (areaObjects().length + 1);
                region.IsCorrect = false;
              }
              checkpoint();
              areaObjects().push(region);
              hotspotError.hidden = true;
              renderHotspotEditor();
            };
            hotspotBoard.onlostpointercapture = () => {
              const drag = hotspotDrag;
              hotspotDrag = null;
              if (drag?.region || drag?.imageEdge) renderHotspotEditor();
              else drag?.rect.remove();
            };
            document.getElementById('cancel-hotspot').onclick = () => hotspotDialog.close();
            document.getElementById('hotspot-form').onsubmit = event => {
              event.preventDefault();
              if (hotspotApply.disabled) return;
              if (editingPlacement) {
                const targets = areaObjects().filter(item => item.IsTarget);
                const sources = new Set(areaObjects().filter(item => !item.IsTarget).map(item => item.Id));
                if (!targets.length || targets.some(target => !sources.has(target.CorrectSourceId))) {
                  hotspotError.textContent = 'Draw sources and targets and choose the correct source for every target.';
                  hotspotError.hidden = false;
                  return;
                }
                selectedQuestion.placementBackgroundChanged ||= selectedQuestion.selectPlace.Background !== hotspotDraft.Background;
                selectedQuestion.selectPlace = hotspotDraft;
                selectedQuestion.placementChanged = examChanged = true;
                status.textContent = 'Select and Place changes applied.';
                hotspotDialog.close();
                return;
              }
              const correct = hotspotDraft.Regions.filter(region => region.IsCorrect).length;
              if (hotspotDraft.Regions.length && (!correct || (!hotspotMultiple.checked && correct > 1))) {
                hotspotError.textContent = !correct ? 'Mark at least one region correct.' :
                  'Allow multiple selections or mark only one region correct.';
                hotspotError.hidden = false;
                return;
              }
              hotspotDraft.MultipleTargets = hotspotMultiple.checked;
              selectedQuestion.hotspotBackgroundChanged ||= selectedQuestion.hotspot.Background !== hotspotDraft.Background;
              selectedQuestion.hotspot = hotspotDraft;
              selectedQuestion.hotspotChanged = true;
              examChanged = true;
              status.textContent = 'Hotspot changes applied.';
              hotspotDialog.close();
            };

            function renderHotspot(fieldset, hotspot) {
              const width = Number(hotspot.Width);
              const height = Number(hotspot.Height);
              const hasCanvas = width > 0 && height > 0 && Number.isFinite(width) && Number.isFinite(height);
              const regions = hasCanvas && Array.isArray(hotspot.Regions)
                ? hotspot.Regions.filter(region => region && [region.X, region.Y, region.Width, region.Height].every(Number.isFinite)
                    && region.Width > 0 && region.Height > 0 && region.X < width && region.Y < height
                    && region.X + region.Width > 0 && region.Y + region.Height > 0)
                : [];
              fieldset.hidden = false;
              fieldset.querySelector('legend').textContent = hotspot.MultipleTargets ? 'Select all applicable areas' : 'Select an area';
              const count = document.createElement('div');
              count.setAttribute('role', 'status');
              count.textContent = regions.length ? 'No areas selected' : 'This hotspot has no clickable regions.';
              fieldset.append(count);
              if (!hasCanvas) return null;

              const board = document.createElement('div');
              board.className = 'hotspot-board';
              board.style.width = width + 'px';
              board.style.aspectRatio = width + ' / ' + height;
              const image = answerAreaImage(hotspot);
              if (image) board.append(image);
              fieldset.append(board);
              if (!regions.length) return null;

              const picked = new Set();
              const buttons = regions.map((region, index) => {
                const button = document.createElement('button');
                button.type = 'button';
                button.className = 'hotspot-region';
                button.setAttribute('aria-label', 'Area ' + (index + 1));
                button.setAttribute('aria-pressed', 'false');
                const left = Math.max(0, region.X);
                const top = Math.max(0, region.Y);
                button.style.left = left / width * 100 + '%';
                button.style.top = top / height * 100 + '%';
                button.style.width = (Math.min(width, region.X + region.Width) - left) / width * 100 + '%';
                button.style.height = (Math.min(height, region.Y + region.Height) - top) / height * 100 + '%';
                button.onclick = () => {
                  const wasSelected = picked.has(index);
                  if (!hotspot.MultipleTargets) picked.clear();
                  if (wasSelected) picked.delete(index);
                  else picked.add(index);
                  buttons.forEach((target, position) => target.setAttribute('aria-pressed', String(picked.has(position))));
                  count.textContent = picked.size ? picked.size + ' selected' : 'No areas selected';
                };
                board.append(button);
                return button;
              });
              return () => {
                const labels = regions.map((region, i) => region.Label || 'Area ' + (i + 1));
                buttons.forEach((button, i) => {
                  button.classList.toggle('correct', regions[i].IsCorrect === true);
                  button.classList.toggle('incorrect', picked.has(i) && regions[i].IsCorrect !== true);
                  button.setAttribute('aria-label', labels[i] + (regions[i].IsCorrect ? ', correct' : ''));
                  button.disabled = true;
                });
                return [labels.filter((_, i) => picked.has(i)), labels.filter((_, i) => regions[i].IsCorrect === true)];
              };
            }

            function renderSelectPlace(fieldset, data, actions) {
              fieldset.hidden = false;
              fieldset.querySelector('legend').textContent = 'Drag each answer to a target';
              const width = Number(data.Width);
              const height = Number(data.Height);
              const image = answerAreaImage(data);
              const notice = document.createElement('p');
              notice.setAttribute('role', 'status');
              fieldset.append(notice);
              if (!image || !Number.isFinite(width) || !Number.isFinite(height) || width <= 0 || height <= 0) {
                notice.textContent = 'This question has no usable answer-area image.';
                return null;
              }
              const board = document.createElement('div');
              board.className = 'hotspot-board';
              board.style.width = width + 'px';
              board.style.aspectRatio = width + ' / ' + height;
              image.draggable = false;
              board.append(image);
              fieldset.append(board);
              const objects = Array.isArray(data.Objects) ? data.Objects.filter(item => item?.Id &&
                [item.X, item.Y, item.Width, item.Height].every(Number.isFinite) && item.X >= 0 && item.Y >= 0 &&
                item.Width > 0 && item.Height > 0 && item.X < width && item.Y < height) : [];
              const sources = new Map(objects.filter(item => !item.IsTarget).map(item => [item.Id, item]));
              const targets = objects.filter(item => item.IsTarget);
              if (!sources.size || !targets.length) {
                notice.textContent = 'This question needs saved sources and drop targets.';
                return null;
              }
              notice.textContent = 'You can also select a source, then select a target.';
              const transfers = 'application/x-certexam-select-place';
              const placements = new Map();
              const sourceButtons = new Map();
              let selected = null;
              const label = (item, fallback) => item.Label || fallback;
              function select(id) {
                selected = id;
                for (const [key, button] of sourceButtons) button.setAttribute('aria-pressed', String(id === key));
              }
              function overlay(item, className) {
                const button = document.createElement('button');
                button.type = 'button';
                button.className = 'hotspot-region ' + className;
                positionHotspotRect(button, item, width, height);
                board.append(button);
                return button;
              }
              for (const [id, source] of sources) {
                const button = overlay(source, 'placement-source');
                button.title = label(source, 'Source');
                button.setAttribute('aria-label', button.title);
                button.setAttribute('aria-pressed', 'false');
                button.draggable = true;
                button.onclick = () => select(selected === id ? null : id);
                button.ondragstart = event => {
                  event.dataTransfer.setData(transfers, id);
                  event.dataTransfer.effectAllowed = 'copy';
                  select(id);
                };
                sourceButtons.set(id, button);
              }
              const targetButtons = targets.map(target => {
                const button = overlay(target, 'placement-target');
                const targetName = label(target, 'Target');
                function showPlacement(source) {
                  button.replaceChildren();
                  button.setAttribute('aria-label', targetName + (source ? ': ' + label(source, 'Source') : ': empty'));
                  if (!source) return;
                  const crop = document.createElement('span');
                  crop.className = 'placement-crop';
                  const fragment = image.cloneNode();
                  fragment.alt = '';
                  fragment.style.width = width / source.Width * 100 + '%';
                  fragment.style.height = height / source.Height * 100 + '%';
                  fragment.style.left = -source.X / source.Width * 100 + '%';
                  fragment.style.top = -source.Y / source.Height * 100 + '%';
                  crop.append(fragment);
                  button.append(crop);
                }
                function place(id) {
                  const source = sources.get(id);
                  if (!source) return;
                  placements.set(target.Id, id);
                  showPlacement(source);
                  select(null);
                  notice.textContent = label(source, 'Source') + ' placed in ' + targetName + '.';
                }
                showPlacement(null);
                button.onclick = () => place(selected);
                button.ondragover = event => {
                  if (!event.dataTransfer.types.includes(transfers)) return;
                  event.preventDefault();
                  event.dataTransfer.dropEffect = 'copy';
                  button.classList.add('drop-ready');
                };
                button.ondragleave = () => button.classList.remove('drop-ready');
                button.ondrop = event => {
                  event.preventDefault();
                  button.classList.remove('drop-ready');
                  place(event.dataTransfer.getData(transfers));
                };
                return {button, showPlacement};
              });
              const reset = document.createElement('button');
              reset.type = 'button';
              reset.textContent = 'Reset placements';
              reset.onclick = () => {
                placements.clear();
                select(null);
                targetButtons.forEach(({showPlacement}) => showPlacement(null));
                notice.textContent = 'Placements cleared.';
              };
              fieldset.append(reset);
              if (!actions) return;
              const check = document.createElement('button');
              check.type = 'button';
              check.textContent = 'Check Answer';
              check.onclick = () => {
                // Match Alpha's preview scoring, including incomplete authored solutions.
                if (targets.some(target => !sources.has(target.CorrectSourceId))) {
                  notice.textContent = 'Authoring solution is incomplete. Configure all targets on the Solution tab.';
                  return;
                }
                const matches = targets.filter(target => placements.get(target.Id) === target.CorrectSourceId).length;
                notice.textContent = matches + ' of ' + targets.length + ' targets match the solution. ' +
                  (matches === targets.length ? 'Correct.' : 'Needs review.');
              };
              const candidate = document.createElement('dialog');
              candidate.className = 'candidate-response';
              candidate.setAttribute('aria-label', 'Candidate Response');
              const candidateTitle = document.createElement('h2');
              candidateTitle.textContent = 'Candidate Response';
              const footer = document.createElement('footer');
              const saveResponse = document.createElement('button');
              saveResponse.type = 'button';
              saveResponse.textContent = 'Save Response';
              saveResponse.onclick = () => candidate.close('save');
              const cancel = document.createElement('button');
              cancel.type = 'button';
              cancel.textContent = 'Cancel';
              cancel.onclick = () => candidate.close('cancel');
              footer.append(saveResponse, cancel);
              candidate.append(candidateTitle, footer);
              actions.after(candidate);
              const open = document.createElement('button');
              open.type = 'button';
              open.textContent = 'Open Interactive';
              let prior;
              open.onclick = () => {
                prior = new Map(placements);
                candidate.returnValue = '';
                candidate.insertBefore(fieldset, footer);
                candidate.showModal();
              };
              candidate.onclose = () => {
                actions.before(fieldset);
                if (candidate.returnValue !== 'save') {
                  placements.clear();
                  for (const [target, source] of prior) placements.set(target, source);
                  targets.forEach((target, index) =>
                    targetButtons[index].showPlacement(sources.get(placements.get(target.Id))));
                }
                select(null);
                notice.textContent = placements.size + ' of ' + targets.length + ' targets filled.';
                open.focus();
              };
              actions.append(open, check);
              return (show = true) => {
                const summary = (target, id) => {
                  const source = sources.get(id);
                  return label(target, 'Target') + ': ' + (source ? label(source, 'Source') : 'Unanswered');
                };
                const response = targets.filter(target => placements.has(target.Id))
                  .map(target => summary(target, placements.get(target.Id)));
                const correct = targets.filter(target => sources.has(target.CorrectSourceId))
                  .map(target => summary(target, target.CorrectSourceId));
                select(null);
                for (const button of sourceButtons.values()) {
                  button.draggable = !show;
                  button.disabled = show;
                }
                targets.forEach((target, index) => {
                  const {button, showPlacement} = targetButtons[index];
                  const answer = sources.get(target.CorrectSourceId);
                  if (answer) {
                    const matches = placements.get(target.Id) === target.CorrectSourceId;
                    button.classList.toggle('correct', show && matches);
                    button.classList.toggle('incorrect', show && !matches && placements.has(target.Id));
                  }
                  showPlacement(show && answer ? answer : sources.get(placements.get(target.Id)));
                  button.disabled = show;
                });
                reset.disabled = check.disabled = open.disabled = show;
                return [response, correct];
              };
            }

            function renderStudentPreview() {
              studentView.replaceChildren(document.getElementById('student-question-template').content.cloneNode(true));
              const title = studentView.querySelector('.exam-title');
              title.textContent = workspaceMode === 'exam' ? document.getElementById('exam-title').textContent : '';
              title.hidden = !title.textContent;
              studentView.querySelector('.stem').append(...[...editor.childNodes].map(node => node.cloneNode(true)));

              const fieldset = studentView.querySelector('fieldset');
              const actions = studentView.querySelector('.preview-actions');
              const answerPanel = studentView.querySelector('.answer-panel');
              const choices = JSON.parse(readAnswers());
              fieldset.hidden = answers.hidden;
              actions.hidden = answers.hidden && !explanation.textContent.trim() && !explanation.children.length;
              const letter = index => String.fromCharCode(65 + index);
              const hotspot = workspaceMode === 'exam' ? selectedQuestion?.hotspot : null;
              const selectPlace = workspaceMode === 'exam' ? selectedQuestion?.selectPlace : null;
              const revealInteractive = hotspot ? renderHotspot(fieldset, hotspot) :
                selectPlace ? renderSelectPlace(fieldset, selectPlace, actions) : null;
              if (revealInteractive) actions.hidden = false;
              choices.Choices.forEach((choice, index) => {
                if (!choice.trim() && !previewChoiceHtml[index]) return;
                const label = document.createElement('label');
                label.className = 'choice';
                const input = document.createElement('input');
                input.type = choices.Multiple ? 'checkbox' : 'radio';
                input.name = 'response';
                input.value = index;
                const text = document.createElement('div');
                const prefix = document.createElement('b');
                prefix.textContent = letter(index) + '. ';
                text.append(prefix);
                if (previewChoiceHtml[index]) text.append(...cleanMarkup(previewChoiceHtml[index]).childNodes);
                else text.append(choice);
                label.append(input, text);
                fieldset.append(label);
              });
              actions.querySelector('button').onclick = event => {
                if (selectPlace && !answerPanel.hidden) {
                  revealInteractive?.(false);
                  answerPanel.hidden = true;
                  answerPanel.querySelector('.explanation').replaceChildren();
                  event.currentTarget.textContent = 'Show Answer';
                  return;
                }
                const picked = [];
                for (const input of fieldset.querySelectorAll('input')) {
                  const index = Number(input.value);
                  if (input.checked) picked.push(letter(index));
                  if (choices.Correct.includes(index)) input.parentElement.classList.add('correct');
                  else if (input.checked) input.parentElement.classList.add('incorrect');
                  input.disabled = true;
                }
                const [response, correct] = revealInteractive ? revealInteractive() : [picked, choices.Correct.map(letter)];
                answerPanel.querySelector('.selected').textContent = response.join(', ') || 'Unanswered';
                answerPanel.querySelector('.correct-letters').textContent = correct.join(', ') || (hotspot || selectPlace ? 'No answer key configured' : 'None');
                const notes = answerPanel.querySelector('.explanation');
                if (explanation.hasChildNodes()) notes.append(...[...explanation.childNodes].map(node => node.cloneNode(true)));
                else notes.textContent = 'No explanation was provided.';
                answerPanel.hidden = false;
                event.currentTarget.textContent = selectPlace ? 'Hide Answer' : 'Answer shown';
                event.currentTarget.disabled = !selectPlace;
                answerPanel.scrollIntoView({block: 'nearest'});
              };
            }

            function openPreviewLink(event) {
              const link = event.target.closest('a[href]');
              if (!link) return;
              event.preventDefault();
              const href = webAddress(link.getAttribute('href') || '');
              if (href) window.location.href = 'https://certexam.invalid/open-link?url=' + encodeURIComponent(href);
            }

            window.togglePreview = () => {
              preview = !preview;
              if (preview) renderStudentPreview();
              else studentView.replaceChildren();
              authoringView.hidden = preview;
              studentPreview.hidden = !preview;
              if (preview) document.getElementById('exam-view-scroll').scrollTop = 0;
              answers.toggleAttribute('data-preview', preview);
              refreshSelectionProperties();
              document.getElementById('answer-instructions').hidden = preview;
              for (const control of answers.querySelectorAll('input,button')) control.disabled = preview;
              selectImage(null);
              for (const field of editors) field.contentEditable = preview ? 'false' : 'true';
              refreshFormattingControls();
              previewButton.setAttribute('aria-selected', String(preview));
              editQuestionTab.setAttribute('aria-selected', String(!preview));
              previewButton.tabIndex = preview ? 0 : -1;
              editQuestionTab.tabIndex = preview ? -1 : 0;
              document.getElementById('question-view').setAttribute('aria-labelledby',
                preview ? previewButton.id : editQuestionTab.id);
              status.textContent = preview ? 'Student preview' : '';
              if (!preview && !questionTabs.contains(document.activeElement)) focused.focus();
            };

            function insertClipboardHtml(html) {
              const clean = cleanMarkup(html);
              if (!clean.hasChildNodes() || !document.execCommand('insertHTML', false, clean.innerHTML)) return false;
              dirty = true;
              const count = clean.querySelectorAll('table').length;
              if (count) status.textContent = 'Pasted ' + count + (count === 1 ? ' editable table.' : ' editable tables.');
              return true;
            }

            function pasteContent(event) {
              const html = event.clipboardData?.getData('text/html');
              if (html && insertClipboardHtml(html)) event.preventDefault();
            }

            for (const field of editors) {
              field.addEventListener('focus', () => { if (focused !== field) selectionRange = null; focused = field; });
              field.addEventListener('pointerdown', () => { selectionRange = null; });
              field.addEventListener('keyup', event => {
                if (['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End', 'PageUp', 'PageDown', 'Escape'].includes(event.key)) {
                  selectionRange = null;
                  rememberSelection();
                }
              });
              field.addEventListener('input', () => { dirty = true; selectionRange = null; rememberSelection(); });
              field.addEventListener('paste', pasteContent);
              field.addEventListener('click', event => {
                const link = event.target.closest('a[href]');
                if (!link) return;
                event.preventDefault();
                if (!preview && !event.ctrlKey && !event.metaKey) return;
                const href = webAddress(link.getAttribute('href'));
                if (href) openLinkInBrowser(href);
              });
            }
            editor.focus();
            document.addEventListener('input', scheduleDraftTitle);
            document.addEventListener('change', scheduleDraftTitle);
            new MutationObserver(scheduleDraftTitle).observe(document.body,
              {subtree: true, childList: true, characterData: true, attributes: true});
            configureAutosave(false, 5);
            scheduleDraftTitle();
          </script>
        </body>
        </html>
        """;
}






import { readFileSync } from 'node:fs';
import assert from 'node:assert/strict';

const graph = JSON.parse(readFileSync(new URL('./crawl.motion.json', import.meta.url), 'utf8'));
const [clip] = graph.Clips;
assert.equal(graph.Id, 'ropebonds.crawl');
assert.equal(graph.Skeleton, 'Nana');
assert.equal(graph.States.find(state => state.Id === graph.Entry).Clip, clip.Id);
assert.equal(clip.Loop, true);
assert.deepEqual(clip.Tracks.map(track => track.Bone), ['BODY_BOTTOM', 'BODY_TOP', 'HEAD']);

for (const { Bone, Keys } of clip.Tracks) {
    assert.equal(Keys[0].Frame, 0, Bone);
    assert.deepEqual(Keys.at(-1), { ...Keys[0], Frame: clip.Duration }, Bone);
    assert.ok(Keys.every((key, i) => i === 0 || key.Frame > Keys[i - 1].Frame), Bone);
    assert.ok(new Set(Keys.map(key => key.Angle)).size > 1, Bone);
}
const [pelvis, torso, head] = clip.Tracks;
assert.ok(pelvis.Keys.every(key => Math.abs(key.Angle + 90) < 10 && key.Y > 40 && key.Y < 55));
assert.ok(torso.Keys.every(key => !key.X && !key.Y));
assert.ok(head.Keys.every(key => !key.X && key.Y === -18));
console.log('CRAWL_MOTION_CHECK PASS');

import { strictEqual } from 'assert';
import Versioning from '../utilities/versioning';

// The Extension Tests launch configuration calls run() in the extension host.
export async function run(): Promise<void> {
    const versioning = new Versioning();
    const cases: [string, string, number][] = [
        ['1.2.3', '1.2.3', 0],
        ['1.2', '1.2.0.0', 0],
        ['1.9.0', '1.10.0', -1],
        ['2.0.0', '1.99.99', 1],
        ['2.4.12', '2.4.3', 1],
        ['2.4.1', '2.4.1.4', -1]
    ];

    for (const [installed, available, expected] of cases) {
        strictEqual(versioning.compare(installed, available), expected, `${installed} vs ${available}`);
    }
    console.log(`Passed ${cases.length} module version comparisons.`);
}

// npm test runs the same checks without launching VS Code.
if (require.main === module) {
    run().catch(error => {
        console.error(error);
        process.exitCode = 1;
    });
}

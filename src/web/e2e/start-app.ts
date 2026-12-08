import { execFileSync, spawn } from 'node:child_process'
import { readFileSync, rmSync, writeFileSync } from 'node:fs'
import { tmpdir } from 'node:os'
import { join } from 'node:path'
import { processIdFile } from './process-id-file.ts'

// starts the complete application with the AppHost, using the built frontend (as when deployed) and a new database
const databaseFileName = 'desic-e2e.db'
for (const suffix of ['', '-shm', '-wal']) {
  // tries again for up to 40 seconds, because a previous run may still be stopping (recursive is necessary for that)
  rmSync(join(tmpdir(), databaseFileName + suffix), { force: true, maxRetries: 20, recursive: true, retryDelay: 200 })
}

// not dotnet run, because ending that on windows also ends the aspire process that removes the containers (see stop-app.ts)
const directory = '../AppHost'
const assembly = execFileSync('dotnet', ['build', directory, '-t:Build', '-getProperty:TargetPath'], { encoding: 'utf8' }).trim()
const launchSettings = JSON.parse(readFileSync(`${directory}/Properties/launchSettings.json`, 'utf8')) as {
  profiles: { https: { applicationUrl: string; environmentVariables: Record<string, string> } }
}
const { applicationUrl, environmentVariables } = launchSettings.profiles.https

const appHost = spawn('dotnet', [assembly], {
  cwd: directory,
  env: {
    ...process.env,
    ...environmentVariables,
    ASPNETCORE_URLS: applicationUrl,
    DbProvider: 'Sqlite',
    Frontend__UseBuiltFiles: 'true',
    'Parameters__keycloak-password': process.env.E2E_PASSWORD,
    'Parameters__keycloak-users-password': process.env.E2E_PASSWORD,
    Sqlite__DatabaseFileName: databaseFileName,
  },
  stdio: 'inherit',
})
writeFileSync(processIdFile, String(appHost.pid))
appHost.on('exit', (code) => process.exit(code ?? 1))

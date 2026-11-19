<template>
  <div>
    <div class="block md:hidden space-y-6">
      <div class="text-left space-y-1">
        <h1
          class="text-3xl font-bold bg-gradient-to-r from-gray-700 to-blue-600 bg-clip-text text-transparent relative inline-block"
        >
          Start enjoying
          <span
            class="absolute inset-0 bg-gradient-to-r from-transparent via-white/50 to-transparent skew-x-[-20deg] animate-shine"
          ></span>
        </h1>
        <p class="text-gray-500 ml-1 text-sm">
          Experiment with the 3 opening cards
        </p>
      </div>

      <AccordionRoot
        class="w-full space-y-4"
        type="single"
        default-value="about"
        collapsible
      >
        <AccordionItem
          value="about"
          class="group rounded-xl border border-gray-200 bg-white shadow-sm overflow-hidden"
        >
          <AccordionHeader class="flex">
            <AccordionTrigger
              class="flex flex-1 items-center justify-between px-6 py-4 transition-all hover:bg-gray-50"
            >
              <div class="flex items-center gap-4">
                <div
                  class="flex h-10 w-10 items-center justify-center rounded-full bg-blue-600 text-white shadow-blue-200 shadow-md"
                >
                  <Server class="h-5 w-5" />
                </div>
                <div class="text-left">
                  <div class="text-base font-semibold text-gray-900">
                    About Proxy
                  </div>
                  <div class="text-xs text-gray-500">Introduction</div>
                </div>
              </div>
              <ChevronDown
                class="h-4 w-4 text-gray-400 transition-transform duration-300 group-data-[state=open]:rotate-180"
              />
            </AccordionTrigger>
          </AccordionHeader>
          <AccordionContent
            class="overflow-hidden text-sm transition-all duration-300 ease-[cubic-bezier(0.87,0,0.13,1)] data-[state=open]:animate-slideDown data-[state=closed]:animate-slideUp"
          >
            <div
              class="px-6 py-4 border-t border-gray-100 bg-white text-gray-600 space-y-2"
            >
              <p>
                Welcome to our Proxy Server! Manage secure proxy connections
                with ease.
              </p>
              <p class="font-medium text-blue-600">
                Start creating your proxy today.
              </p>
            </div>
          </AccordionContent>
        </AccordionItem>

        <AccordionItem
          value="contact"
          class="group rounded-xl border border-gray-200 bg-white shadow-sm overflow-hidden"
        >
          <AccordionHeader class="flex">
            <AccordionTrigger
              class="flex flex-1 items-center justify-between px-6 py-4 transition-all hover:bg-gray-50"
            >
              <div class="flex items-center gap-4">
                <div
                  class="flex h-10 w-10 items-center justify-center rounded-full bg-blue-600 text-white shadow-blue-200 shadow-md"
                >
                  <Contact class="h-5 w-5" />
                </div>
                <div class="text-left">
                  <div class="text-base font-semibold text-gray-900">
                    Contact
                  </div>
                  <div class="text-xs text-gray-500">Get in touch</div>
                </div>
              </div>
              <ChevronDown
                class="h-4 w-4 text-gray-400 transition-transform duration-300 group-data-[state=open]:rotate-180"
              />
            </AccordionTrigger>
          </AccordionHeader>
          <AccordionContent
            class="overflow-hidden text-sm transition-all duration-300 ease-[cubic-bezier(0.87,0,0.13,1)] data-[state=open]:animate-slideDown data-[state=closed]:animate-slideUp"
          >
            <div class="px-6 py-4 border-t border-gray-100 bg-white space-y-3">
              <div class="flex items-center gap-3">
                <Facebook class="h-5 w-5 text-blue-600" />
                <span class="font-medium">/thancau.c12</span>
              </div>
              <div class="flex items-center gap-3">
                <MessageCircle class="h-5 w-5 text-green-600" />
                <span class="font-medium">0365 434 168</span>
              </div>
              <div class="flex items-center gap-3">
                <Mail class="h-5 w-5 text-red-500" />
                <span class="font-medium">dangthancau@gmail.com</span>
              </div>
            </div>
          </AccordionContent>
        </AccordionItem>

        <AccordionItem
          value="info"
          class="group rounded-xl border border-gray-200 bg-white shadow-sm overflow-hidden"
        >
          <AccordionHeader class="flex">
            <AccordionTrigger
              class="flex flex-1 items-center justify-between px-6 py-4 transition-all hover:bg-gray-50"
            >
              <div class="flex items-center gap-4">
                <div
                  class="flex h-10 w-10 items-center justify-center rounded-full bg-blue-500 text-white shadow-blue-200 shadow-md"
                >
                  <InfoIcon class="h-5 w-5" />
                </div>
                <div class="text-left">
                  <div class="text-base font-semibold text-gray-900">
                    Server Info
                  </div>
                  <div class="text-xs text-gray-500">Details & Statistics</div>
                </div>
              </div>
              <div class="flex items-center gap-2">
                <span
                  v-if="proxies.length"
                  class="inline-flex items-center rounded-full bg-green-50 px-2 py-0.5 text-xs font-medium text-green-700 border border-green-200"
                  ><Check class="mr-1 h-3 w-3" />{{
                    proxies.length
                  }}
                  Active</span
                >
                <ChevronDown
                  class="h-4 w-4 text-gray-400 transition-transform duration-300 group-data-[state=open]:rotate-180"
                />
              </div>
            </AccordionTrigger>
          </AccordionHeader>
          <AccordionContent
            class="overflow-hidden text-sm transition-all duration-300 ease-[cubic-bezier(0.87,0,0.13,1)] data-[state=open]:animate-slideDown data-[state=closed]:animate-slideUp"
          >
            <div class="px-6 py-4 border-t border-gray-100 bg-white space-y-4">
              <div class="flex items-center justify-between">
                <span class="text-gray-500 flex items-center gap-2"
                  ><Server class="h-4 w-4" /> Host</span
                >
                <span class="font-medium">{{
                  serverInfo.HostName || "N/A"
                }}</span>
              </div>
              <div class="flex items-center justify-between">
                <span class="text-gray-500 flex items-center gap-2"
                  ><Network class="h-4 w-4" /> IP</span
                >
                <span class="font-mono bg-gray-100 px-2 rounded text-xs">{{
                  serverInfo.IP || "N/A"
                }}</span>
              </div>

              <div class="border-t border-gray-100 pt-3">
                <div
                  class="mb-2 font-medium text-gray-900 flex items-center gap-2"
                >
                  <Radio class="h-4 w-4" /> Proxies
                </div>
                <ul
                  class="space-y-2 max-h-[250px] overflow-y-auto custom-scrollbar pr-1"
                >
                  <li
                    v-for="(p, i) in proxies"
                    :key="i"
                    class="flex justify-between items-center text-xs p-3 rounded bg-gray-50 border border-gray-100"
                  >
                    <div class="flex flex-col gap-1">
                      <div class="font-bold text-gray-800">
                        Port {{ p.Port }}
                      </div>
                      <div class="text-[10px] text-gray-500 font-mono">
                        {{ p.IpPort }}
                      </div>
                    </div>
                    <div class="flex items-center gap-3">
                      <div class="w-16 h-6">
                        <ActivitySparkline
                          :data="p.activityHistory"
                          :color="p.IsRunning ? '#10b981' : '#9ca3af'"
                        />
                      </div>
                      <span
                        :class="[
                          'px-2 py-0.5 rounded-full text-[10px] font-bold border',
                          p.IsRunning
                            ? 'bg-green-50 text-green-700 border-green-200'
                            : 'bg-red-50 text-red-700 border-red-200',
                        ]"
                      >
                        {{ p.IsRunning ? "ON" : "OFF" }}
                      </span>
                    </div>
                  </li>
                </ul>
              </div>
            </div>
          </AccordionContent>
        </AccordionItem>
      </AccordionRoot>
    </div>

    <div class="hidden md:block">
      <TabsRoot class="flex flex-col w-full space-y-6" default-value="info">
        <TabsList class="flex border-b border-gray-200 w-full">
          <TabsTrigger
            value="info"
            class="flex items-center gap-2 px-6 py-3 text-sm font-medium text-gray-500 border-b-2 border-transparent hover:text-blue-600 data-[state=active]:text-blue-600 data-[state=active]:border-blue-600 transition-all focus:outline-none"
          >
            Overview
          </TabsTrigger>
          <TabsTrigger
            value="about"
            class="flex items-center gap-2 px-6 py-3 text-sm font-medium text-gray-500 border-b-2 border-transparent hover:text-blue-600 data-[state=active]:text-blue-600 data-[state=active]:border-blue-600 transition-all focus:outline-none"
          >
            About us
          </TabsTrigger>
          <TabsTrigger
            value="contact"
            class="flex items-center gap-2 px-6 py-3 text-sm font-medium text-gray-500 border-b-2 border-transparent hover:text-blue-600 data-[state=active]:text-blue-600 data-[state=active]:border-blue-600 transition-all focus:outline-none"
          >
            Contact
          </TabsTrigger>
        </TabsList>
        
        <TabsContent value="info" class="space-y-6 animate-fadeIn outline-none">
<div class="grid grid-cols-4 gap-4">
  <div v-for="n in [{l:'System', v:serverInfo.HostName, s:'Hostname', i:`<rect x='2' y='3' width='20' height='14' rx='2' ry='2'></rect><line x1='8' y1='21' x2='16' y2='21'></line><line x1='12' y1='17' x2='12' y2='21'></line>`}, {l:'Connectivity', v:serverInfo.IP, s:'Public IP v4', i:`<circle cx='12' cy='12' r='10'></circle><line x1='2' y1='12' x2='22' y2='12'></line><path d='M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z'></path>`}, {l:'Instances', v:proxies.length, s:'Active Ports', i:`<path d='M4.9 19.1C1 15.2 1 8.8 4.9 4.9M7.8 16.2c-2.3-2.3-2.3-6.1 0-8.5M12 12h.01M16.2 7.8c2.3 2.3 2.3 6.1 0 8.5M19.1 4.9C23 8.8 23 15.2 19.1 19.1'></path>`}, {l:'Activity', v:'Live Monitor', s:'Traffic Chart', f:openSystemActivity, i:`<polyline points='22 12 18 12 15 21 9 3 6 12 2 12'></polyline>`}]" 
    @click="n.f?.()" :class="['group bg-white p-4 rounded-[26px] border border-gray-200/60 shadow-sm transition-all duration-200', n.f ? 'cursor-pointer hover:bg-gray-50 active:scale-95' : '']">
    <div class="flex items-center gap-3 mb-3">
      <div class="w-9 h-9 rounded-full bg-[#ebf5ff] flex items-center justify-center text-[#0866FF]">
        <svg class="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" v-html="n.i"></svg>
      </div>
      <div class="flex flex-col">
        <span class="text-[11px] font-bold text-gray-500 uppercase tracking-tight">{{ n.l }}</span>
        <span class="text-[10px] text-blue-600 font-medium leading-none" v-if="n.f">Online</span>
      </div>
    </div>
    <div class="text-[16px] font-bold text-gray-900 truncate px-0.5 leading-tight">{{ n.v || '---' }}</div>
    <div class="text-[12px] text-gray-500 mt-1 px-0.5 font-normal">{{ n.s }}</div>
  </div>
</div>

          <div
            class="bg-white rounded-xl border border-gray-200 shadow-sm overflow-hidden flex flex-col"
          >
            <div
              class="px-6 py-4 border-b border-gray-200 bg-gray-50/50 flex justify-between items-center shrink-0"
            >
              <div class="flex items-center gap-2">
                <h3 class="font-bold text-gray-900 text-sm">
                  Proxy Instances Monitor
                </h3>
                <span
                  class="bg-gray-200 text-gray-600 text-[10px] px-1.5 py-0.5 rounded-md font-mono"
                  >{{ proxies.length }} total</span
                >
              </div>

              <div class="flex items-center gap-2">
                <button
                  @click="$router.push('/proxy-pool-manager')"
                  class="group flex items-center gap-2 px-3 py-1.5 rounded-md text-xs font-medium text-gray-600 bg-white border border-gray-200 hover:text-blue-600 hover:border-blue-200 transition-all active:scale-95"
                >
                  <Rocket
                    class="h-3.5 w-3.5 transition-transform group-hover:-translate-y-0.5 group-hover:translate-x-0.5"
                  />
                  <span>Proxy Pool</span>
                </button>

                <button
                  @click="fetchInfo"
                  :disabled="loading"
                  class="group flex items-center gap-2 px-3 py-1.5 rounded-md text-xs font-medium text-gray-600 bg-white border border-gray-200 hover:text-blue-600 hover:border-blue-200 transition-all active:scale-95 disabled:opacity-50"
                >
                  <RotateCw
                    :class="[
                      'h-3.5 w-3.5 transition-transform',
                      loading
                        ? 'animate-spin text-blue-600'
                        : 'group-hover:rotate-180',
                    ]"
                  />
                  <span>Refresh Data</span>
                </button>
              </div>
            </div>

            <div
              class="overflow-x-auto overflow-y-auto max-h-[500px] custom-scrollbar"
            >
              <table class="w-full text-left text-sm relative">
                <thead
                  class="bg-gray-50 text-gray-500 text-xs uppercase font-semibold border-b border-gray-100 sticky top-0 z-10 shadow-sm"
                >
                  <tr>
                    <th class="px-6 py-3 w-[150px] bg-gray-50">Port</th>
                    <th class="px-6 py-3 bg-gray-50">Binding Address</th>
                    <th class="px-6 py-3 bg-gray-50">Protocol</th>
                    <th class="px-6 py-3 bg-gray-50">Status</th>
                    <th class="px-6 py-3 w-[160px] text-center bg-gray-50">
                      Activity (5s)
                    </th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-gray-100">
                  <tr
                    v-for="p in proxies"
                    :key="p.Port"
                    class="hover:bg-blue-50/30 transition-colors group"
                  >
                    <td class="px-6 py-3 font-mono font-bold text-gray-700">
                      {{ p.Port }}
                    </td>
                    <td class="px-6 py-3 font-mono text-gray-600 text-xs">
                      <span
                        class="bg-gray-100 px-2 py-1 rounded text-gray-700"
                        >{{ p.IpPort }}</span
                      >
                    </td>
                    <td class="px-6 py-3 text-xs text-gray-500">HTTP</td>
                    <td class="px-6 py-3">
                      <span
                        :class="[
                          'inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-[11px] font-bold border',
                          p.IsRunning
                            ? 'bg-green-50 text-green-700 border-green-200'
                            : 'bg-red-50 text-red-700 border-red-200',
                        ]"
                      >
                        <span
                          :class="[
                            'w-1.5 h-1.5 rounded-full',
                            p.IsRunning ? 'bg-green-500' : 'bg-red-500',
                          ]"
                        ></span>
                        {{ p.IsRunning ? "Running" : "Stopped" }}
                      </span>
                    </td>
                    <td class="px-6 py-1">
                      <div
                        class="flex flex-col items-center justify-center h-full pt-1"
                      >
                        <ActivitySparkline
                          :data="p.activityHistory"
                          :color="p.IsRunning ? '#10b981' : '#9ca3af'"
                          class="w-32 h-8"
                        />
                        <span
                          v-if="p.IsRunning && p.lastRequestCount > 0"
                          class="text-[9px] text-green-600 font-mono mt-0.5 animate-pulse"
                        >
                          {{ p.lastRequestCount }} reqs
                        </span>
                        <span
                          v-else
                          class="text-[9px] text-gray-300 font-mono mt-0.5"
                          >Idle</span
                        >
                      </div>
                    </td>
                  </tr>
                  <tr v-if="!proxies.length">
                    <td
                      colspan="5"
                      class="px-6 py-12 text-center text-gray-400"
                    >
                      <Ghost class="h-8 w-8 mb-2 mx-auto opacity-50" /><span
                        class="text-sm"
                        >No active proxies found.</span
                      >
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </TabsContent>

        <TabsContent value="about" class="animate-fadeIn outline-none">
          <div class="p-8 lg:p-12 space-y-10 max-w-5xl mx-auto text-left">
            <div class="border-b border-gray-100 pb-8 text-center">
              <h3
                class="text-3xl font-extrabold text-gray-900 tracking-tight mb-4"
              >
                Innovating Digital Connectivity since 12/2025
              </h3>
              <p
                class="text-lg text-gray-600 leading-relaxed max-w-3xl mx-auto"
              >
                CProxy System stands at the forefront of network infrastructure
                technology, providing elite-tier proxy solutions for data
                aggregation, market research, and high-concurrency automated
                workloads.
              </p>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-3 gap-8">
              <div class="space-y-3">
                <div
                  class="h-10 w-10 bg-blue-100 rounded-lg flex items-center justify-center text-blue-600"
                >
                  <svg
                    xmlns="http://www.w3.org/2000/svg"
                    class="h-6 w-6"
                    fill="none"
                    viewBox="0 0 24 24"
                    stroke="currentColor"
                  >
                    <path
                      stroke-linecap="round"
                      stroke-linejoin="round"
                      stroke-width="2"
                      d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04kM12 21.48l-8.618-5.94A11.955 11.955 0 012.944 12c0-2.433.73-4.7 1.996-6.57L12 21.48z"
                    />
                  </svg>
                </div>
                <h4
                  class="font-bold text-gray-900 uppercase text-xs tracking-widest"
                >
                  Global Security
                </h4>
                <p class="text-sm text-gray-500">
                  Industry-leading AES-256 encryption ensuring all data transit
                  remains strictly confidential and secure from intercept.
                </p>
              </div>
              <div class="space-y-3">
                <div
                  class="h-10 w-10 bg-emerald-100 rounded-lg flex items-center justify-center text-emerald-600"
                >
                  <svg
                    xmlns="http://www.w3.org/2000/svg"
                    class="h-6 w-6"
                    fill="none"
                    viewBox="0 0 24 24"
                    stroke="currentColor"
                  >
                    <path
                      stroke-linecap="round"
                      stroke-linejoin="round"
                      stroke-width="2"
                      d="M13 10V3L4 14h7v7l9-11h-7z"
                    />
                  </svg>
                </div>
                <h4
                  class="font-bold text-gray-900 uppercase text-xs tracking-widest"
                >
                  Ultra-Low Latency
                </h4>
                <p class="text-sm text-gray-500">
                  Optimized routing protocols and high-bandwidth backbones
                  across 50+ geographic regions for seamless performance.
                </p>
              </div>
              <div class="space-y-3">
                <div
                  class="h-10 w-10 bg-indigo-100 rounded-lg flex items-center justify-center text-indigo-600"
                >
                  <svg
                    xmlns="http://www.w3.org/2000/svg"
                    class="h-6 w-6"
                    fill="none"
                    viewBox="0 0 24 24"
                    stroke="currentColor"
                  >
                    <path
                      stroke-linecap="round"
                      stroke-linejoin="round"
                      stroke-width="2"
                      d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10"
                    />
                  </svg>
                </div>
                <h4
                  class="font-bold text-gray-900 uppercase text-xs tracking-widest"
                >
                  Ethical Sourcing
                </h4>
                <p class="text-sm text-gray-500">
                  100% compliant residential and datacenter networks sourced
                  with full transparency and end-user consent.
                </p>
              </div>
            </div>

            <div class="bg-gray-50 rounded-2xl p-8 border border-gray-100">
              <h4 class="text-xl font-bold text-gray-900 mb-4">Our Mission</h4>
              <p
                class="text-gray-600 leading-relaxed italic border-l-4 border-blue-500 pl-6"
              >
                "To empower businesses with resilient network infrastructures
                that overcome geographic limitations, fostering a borderless
                digital economy through transparency, innovation, and unwavering
                technical support."
              </p>
            </div>
          </div>
        </TabsContent>
        <TabsContent value="contact" class="animate-fadeIn outline-none">
          <div class="p-8 lg:p-12 space-y-10 max-w-5xl mx-auto text-left">
            <div class="text-center mb-12">
              <h3
                class="text-3xl font-extrabold text-gray-900 tracking-tight mb-4"
              >
                Get in Touch
              </h3>
              <p class="text-gray-500">
                Our support engineers are available 24/7/365 to assist with your
                infrastructure needs.
              </p>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-12">
              <div class="space-y-8">
                <div class="flex items-start gap-4">
                  <div
                    class="bg-blue-600 p-3 rounded-xl shadow-lg shadow-blue-200"
                  >
                    <svg
                      xmlns="http://www.w3.org/2000/svg"
                      class="h-6 w-6 text-white"
                      fill="none"
                      viewBox="0 0 24 24"
                      stroke="currentColor"
                    >
                      <path
                        stroke-linecap="round"
                        stroke-linejoin="round"
                        stroke-width="2"
                        d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"
                      />
                    </svg>
                  </div>
                  <div>
                    <h5 class="font-bold text-gray-900">Enterprise Email</h5>
                    <p class="text-blue-600 font-medium">support@cproxy.local</p>
                    <p class="text-xs text-gray-400 mt-1">
                      Typical response time: &lt; 2 hours
                    </p>
                  </div>
                </div>

                <div class="flex items-start gap-4">
                  <div
                    class="bg-indigo-600 p-3 rounded-xl shadow-lg shadow-indigo-200"
                  >
                    <svg
                      xmlns="http://www.w3.org/2000/svg"
                      class="h-6 w-6 text-white"
                      fill="none"
                      viewBox="0 0 24 24"
                      stroke="currentColor"
                    >
                      <path
                        stroke-linecap="round"
                        stroke-linejoin="round"
                        stroke-width="2"
                        d="M17 8h2a2 2 0 012 2v6a2 2 0 01-2 2h-2v4l-4-4H9a1.994 1.994 0 01-1.414-.586m0 0L11 14h4a2 2 0 002-2V6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2v4l.586-.586z"
                      />
                    </svg>
                  </div>
                  <div>
                    <h5 class="font-bold text-gray-900">Technical Support</h5>
                    <p class="text-gray-600">
                      Available via Telegram:
                      <span class="text-indigo-600">@Support_CProxy</span>
                    </p>
                    <p class="text-gray-600">
                      Skype:
                      <span class="text-indigo-600">live:.cid.cproxy_ops</span>
                    </p>
                  </div>
                </div>

                <div class="flex items-start gap-4">
                  <div
                    class="bg-gray-800 p-3 rounded-xl shadow-lg shadow-gray-200"
                  >
                    <svg
                      xmlns="http://www.w3.org/2000/svg"
                      class="h-6 w-6 text-white"
                      fill="none"
                      viewBox="0 0 24 24"
                      stroke="currentColor"
                    >
                      <path
                        stroke-linecap="round"
                        stroke-linejoin="round"
                        stroke-width="2"
                        d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z"
                      />
                      <path
                        stroke-linecap="round"
                        stroke-linejoin="round"
                        stroke-width="2"
                        d="M15 11a3 3 0 11-6 0 3 3 0 016 0z"
                      />
                    </svg>
                  </div>
                  <div>
                    <h5 class="font-bold text-gray-900">Headquarters</h5>
                    <p class="text-gray-600">CProxy Technology Center</p>
                    <p class="text-gray-600">DN</p>
                    <p class="text-gray-600 font-medium">VietNam 0500</p>
                  </div>
                </div>
              </div>

              <div
                class="bg-white border border-gray-200 rounded-2xl p-6 shadow-sm"
              >
                <h5 class="font-bold text-gray-900 mb-4">Quick Inquiry</h5>
                <div class="space-y-4">
                  <input
                    type="text"
                    placeholder="Your Name"
                    class="w-full px-4 py-2 bg-gray-50 border border-gray-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                  <input
                    type="email"
                    placeholder="Work Email"
                    class="w-full px-4 py-2 bg-gray-50 border border-gray-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                  <textarea
                    placeholder="How can we help you?"
                    rows="4"
                    class="w-full px-4 py-2 bg-gray-50 border border-gray-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  ></textarea>
                  <button
                    class="w-full py-2 bg-blue-600 text-white font-bold rounded-lg hover:bg-blue-700 transition-colors"
                  >
                    Send Message
                  </button>
                </div>
              </div>
            </div>
          </div>
        </TabsContent>
      </TabsRoot>
    </div>

    <div class="flex justify-center mt-8 md:hidden">
      <button
        @click="$router.push('/proxy-pool-manager')"
        class="group relative inline-flex items-center justify-center gap-2 overflow-hidden rounded-xl bg-gradient-to-br from-blue-600 to-blue-500 px-8 py-2.5 text-sm font-semibold text-white shadow-lg shadow-blue-500/30 transition-all hover:scale-105 hover:shadow-blue-500/50 active:scale-95"
      >
        <Rocket
          class="h-4 w-4 transition-transform group-hover:-translate-y-1 group-hover:translate-x-1"
        />
        <span>Proxy Pool Manager</span>
      </button>
    </div>

    <DialogRoot v-model:open="showActivityDialog">
      <DialogPortal>
        <DialogOverlay
          class="fixed inset-0 z-[60] bg-black/40 backdrop-blur-sm data-[state=open]:animate-fadeIn data-[state=closed]:animate-fadeOut"
        />
        <DialogContent
          class="fixed left-1/2 top-1/2 z-[60] w-[95%] max-w-xl -translate-x-1/2 -translate-y-1/2 bg-white rounded-xl shadow-2xl p-0 outline-none overflow-hidden data-[state=open]:animate-scaleIn data-[state=closed]:animate-scaleOut"
        >
          <div
            class="px-5 py-4 border-b border-gray-100 flex items-center justify-between bg-orange-50/30"
          >
            <div class="flex items-center gap-3">
              <div
                class="p-2 bg-orange-100 text-orange-600 rounded-lg shadow-sm border border-orange-200"
              >
                <Activity class="h-5 w-5" />
              </div>
              <div>
                <div class="text-sm font-bold text-gray-900">
                  System Activity
                </div>
                <div class="text-xs text-gray-500 flex items-center gap-1">
                  <span
                    class="w-1.5 h-1.5 rounded-full bg-green-500 animate-pulse"
                  ></span>
                  Aggregating Traffic (All Proxies)
                </div>
              </div>
            </div>
            <DialogClose
              class="text-gray-400 hover:text-gray-600 p-1.5 rounded hover:bg-gray-100 transition-colors"
              ><X class="h-5 w-5"
            /></DialogClose>
          </div>

          <div class="p-6 space-y-4">
            <div
              class="flex items-center justify-between text-xs text-gray-500 font-mono mb-2"
            >
              <span>System Load (Requests / 3s)</span>
              <span>Realtime Window: ~3 mins</span>
            </div>

            <div
              class="h-64 w-full border border-gray-200 rounded-xl bg-gray-50 relative overflow-hidden flex items-end shadow-inner"
            >
              <div class="absolute inset-0 grid grid-cols-6 grid-rows-4 z-0">
                <div
                  v-for="i in 24"
                  :key="i"
                  class="border-r border-t border-gray-200/50"
                ></div>
              </div>

              <div class="relative z-10 w-full h-full p-2">
                <ActivitySparkline :data="systemActivityData" color="#f97316" />
              </div>
            </div>

            <div class="grid grid-cols-3 gap-4 pt-2">
              <div
                class="bg-gray-50 p-3 rounded-lg border border-gray-100 text-center"
              >
                <div
                  class="text-[10px] text-gray-400 uppercase font-bold tracking-wider"
                >
                  Active Proxies
                </div>
                <div class="text-lg font-bold text-gray-900">
                  {{ proxies.filter((p) => p.IsRunning).length }}
                </div>
              </div>
              <div
                class="bg-gray-50 p-3 rounded-lg border border-gray-100 text-center"
              >
                <div
                  class="text-[10px] text-gray-400 uppercase font-bold tracking-wider"
                >
                  Total Traffic
                </div>
                <div class="text-lg font-bold text-orange-600">
                  {{ currentTotalReqs }} reqs
                </div>
              </div>
              <div
                class="bg-gray-50 p-3 rounded-lg border border-gray-100 text-center"
              >
                <div
                  class="text-[10px] text-gray-400 uppercase font-bold tracking-wider"
                >
                  Status
                </div>
                <div class="text-lg font-bold text-green-600">Stable</div>
              </div>
            </div>
          </div>
        </DialogContent>
      </DialogPortal>
    </DialogRoot>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from "vue";
import { apiRequest } from "@/utils/api";
import ActivitySparkline from "@/components/ActivitySparkline.vue";
import {
  AccordionRoot,
  AccordionItem,
  AccordionHeader,
  AccordionTrigger,
  AccordionContent,
  TabsRoot,
  TabsList,
  TabsTrigger,
  TabsContent,
  DialogRoot,
  DialogPortal,
  DialogOverlay,
  DialogContent,
  DialogClose,
} from "radix-vue";
import {
  Server,
  Info as InfoIcon,
  Contact,
  Facebook,
  MessageCircle,
  Mail,
  Radio,
  Rocket,
  Check,
  Network,
  ChevronDown,
  RotateCw,
  Activity,
  Ghost,
  X,
} from "lucide-vue-next";

const emit = defineEmits(["notify"]);
const serverInfo = ref({ HostName: "", IP: "", Proxies: [] });
const proxies = ref([]);
const loading = ref(false);

const createEmptyDataPoint = () => ({
  value: 0,
  domain: "",
  clientIP: "",
  method: "",
  timestamp: null,
});

// System Activity State
const showActivityDialog = ref(false);
const systemActivityData = ref(
  Array.from({ length: 60 }, createEmptyDataPoint)
);
const currentTotalReqs = ref(0);
let chartUpdateInterval = null;

const contacts = [
  {
    title: "Facebook",
    info: "/thancau.c12",
    icon: Facebook,
    color: "text-blue-600",
  },
  {
    title: "Zalo",
    info: "0365 434 168",
    icon: MessageCircle,
    color: "text-green-600",
  },
  {
    title: "Email",
    info: "dangthancau@gmail.com",
    icon: Mail,
    color: "text-red-500",
  },
];

const openSystemActivity = () => {
  showActivityDialog.value = true;
};

// --- LOGIC CẬP NHẬT BIỂU ĐỒ ---
const updateChartsFromRealLogs = async () => {
  const activeProxies = proxies.value.filter((p) => p.IsRunning);
  let totalRequestsInInterval = 0;
  let systemRepresentativeLog = null;

  await Promise.all(
    activeProxies.map(async (proxy) => {
      try {
        const logsData = await apiRequest("/logs", "GET", { port: proxy.Port });
        const now = new Date();
        const timeWindow = new Date(now.getTime() - 4000); // 4s window

        let recentLogs = [];
        if (Array.isArray(logsData)) {
          recentLogs = logsData.filter((log) => {
            const logObj = typeof log === "string" ? { timestamp: null } : log;
            if (logObj.timestamp)
              return new Date(logObj.timestamp) >= timeWindow;
            return false;
          });
        }

        const count = recentLogs.length;
        totalRequestsInInterval += count;

        const repLog = count > 0 ? recentLogs[0] : { domain: "", clientIP: "" };
        if (count > 0) systemRepresentativeLog = repLog;

        const dataPoint = {
          value: count,
          domain: repLog.domain || "",
          clientIP: repLog.clientIP || "",
          method: repLog.method || "",
          timestamp: new Date().toISOString(),
        };

        if (!proxy.activityHistory)
          proxy.activityHistory = Array(15).fill(createEmptyDataPoint());
        proxy.activityHistory.push(dataPoint);
        if (proxy.activityHistory.length > 15) proxy.activityHistory.shift();
        proxy.lastRequestCount = count;
      } catch (e) {
        if (proxy.activityHistory) {
          proxy.activityHistory.push(createEmptyDataPoint());
          if (proxy.activityHistory.length > 15) proxy.activityHistory.shift();
        }
      }
    })
  );

  currentTotalReqs.value = totalRequestsInInterval;
  const systemPoint = {
    value: totalRequestsInInterval,
    domain: systemRepresentativeLog ? systemRepresentativeLog.domain : "",
    clientIP: systemRepresentativeLog ? systemRepresentativeLog.clientIP : "",
    timestamp: new Date().toISOString(),
  };

  systemActivityData.value.push(systemPoint);
  if (systemActivityData.value.length > 60) systemActivityData.value.shift();
};

const fetchInfo = async () => {
  loading.value = true;
  try {
    const data = await apiRequest("/server/info");
    serverInfo.value = {
      ...data,
      Proxies:
        typeof data.Proxies === "string"
          ? JSON.parse(data.Proxies)
          : data.Proxies || [],
    };

    const newProxies = serverInfo.value.Proxies || [];
    proxies.value = newProxies.map((p) => {
      const existing = proxies.value.find((x) => x.Port === p.Port);
      return {
        ...p,
        activityHistory: existing
          ? existing.activityHistory
          : Array(15).fill(createEmptyDataPoint()),
        lastRequestCount: existing ? existing.lastRequestCount : 0,
      };
    });
  } catch (e) {
    emit("notify", "Failed to update server info", "error");
  } finally {
    setTimeout(() => (loading.value = false), 500);
  }
};

onMounted(() => {
  fetchInfo();
  chartUpdateInterval = setInterval(updateChartsFromRealLogs, 3000);
});

onUnmounted(() => {
  if (chartUpdateInterval) clearInterval(chartUpdateInterval);
});
</script>

<style scoped>
@keyframes shine {
  0% {
    transform: translateX(-100%) skewX(-20deg);
  }
  100% {
    transform: translateX(200%) skewX(-20deg);
  }
}
.animate-shine {
  animation: shine 3s infinite linear;
}

/* Dialog Animation */
@keyframes scaleIn {
  from {
    opacity: 0;
    transform: translate(-50%, -50%) scale(0.95);
  }
  to {
    opacity: 1;
    transform: translate(-50%, -50%) scale(1);
  }
}
@keyframes scaleOut {
  from {
    opacity: 1;
    transform: translate(-50%, -50%) scale(1);
  }
  to {
    opacity: 0;
    transform: translate(-50%, -50%) scale(0.95);
  }
}
.data-\[state\=open\]\:animate-scaleIn[data-state="open"] {
  animation: scaleIn 0.2s cubic-bezier(0.16, 1, 0.3, 1);
}
.data-\[state\=closed\]\:animate-scaleOut[data-state="closed"] {
  animation: scaleOut 0.2s cubic-bezier(0.16, 1, 0.3, 1);
}

.animate-fadeIn {
  animation: fadeIn 0.3s ease-out;
}
@keyframes fadeIn {
  from {
    opacity: 0;
    transform: translateY(5px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

/* Accordion Animation */
@keyframes slideDown {
  from {
    height: 0;
  }
  to {
    height: var(--radix-accordion-content-height);
  }
}
@keyframes slideUp {
  from {
    height: var(--radix-accordion-content-height);
  }
  to {
    height: 0;
  }
}
.data-\[state\=open\]\:animate-slideDown[data-state="open"] {
  animation: slideDown 0.3s cubic-bezier(0.87, 0, 0.13, 1);
}
.data-\[state\=closed\]\:animate-slideUp[data-state="closed"] {
  animation: slideUp 0.3s cubic-bezier(0.87, 0, 0.13, 1);
}

/* Custom Scrollbar */
.custom-scrollbar::-webkit-scrollbar {
  width: 6px;
}
.custom-scrollbar::-webkit-scrollbar-track {
  background: #f1f5f9;
}
.custom-scrollbar::-webkit-scrollbar-thumb {
  background: #cbd5e1;
  border-radius: 4px;
}
</style>

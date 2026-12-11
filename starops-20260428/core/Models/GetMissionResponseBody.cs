// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class GetMissionResponseBody : TeaModel {
        /// <summary>
        /// <para>The blueprint scheduling configuration of the mission. Currently, cron (scheduled) and event (event-triggered) types are supported. The calendar type is not supported. The total number of blueprints under a single mission cannot exceed 10.</para>
        /// </summary>
        [NameInMap("blueprint")]
        [Validation(Required=false)]
        public GetMissionResponseBodyBlueprint Blueprint { get; set; }
        public class GetMissionResponseBodyBlueprint : TeaModel {
            /// <summary>
            /// <para>Reserved field. Not currently supported. The list of calendar-based scheduled blueprints. Do not use this field.</para>
            /// </summary>
            [NameInMap("calendar")]
            [Validation(Required=false)]
            public List<GetMissionResponseBodyBlueprintCalendar> Calendar { get; set; }
            public class GetMissionResponseBodyBlueprintCalendar : TeaModel {
                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The concurrent execution policy. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>skip: Skips the current trigger if the previous task is not completed.</description></item>
                /// <item><description>queue: Queues the task for execution.
                /// Default value: skip.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The trigger delay time in seconds. Valid values: 0 to 86400. Default value: 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The description of the blueprint. The length cannot exceed 512 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Periodically checks the health status of core services daily and outputs an inspection report</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The display name of the blueprint. The length cannot exceed 255 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily health inspection</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) Specifies whether the blueprint is enabled.</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The unique identifier of the blueprint. It must be unique within the current mission and be 1 to 64 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>calendar-daily-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The task scheduling priority. Valid values: 1 to 10. A larger value indicates a higher priority. Default value: 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The execution instruction (prompt) passed to the digital employee when the task is triggered. The length cannot exceed 65,536 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Check the error logs and latency metrics of core services over the past 24 hours, and output an inspection summary</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The iCalendar RRULE recurrence rule expression that complies with RFC 5545. The length cannot exceed 1,024 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FREQ=WEEKLY;BYDAY=MO,WE,FR;BYHOUR=9;BYMINUTE=0</para>
                /// </summary>
                [NameInMap("rrule")]
                [Validation(Required=false)]
                public string Rrule { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) Specifies whether to trigger execution immediately after creation or enabling. Do not use this field.</para>
                /// </summary>
                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The scheduling time zone in the ±HHMM format. Default value: +0800.</para>
                /// 
                /// <b>Example:</b>
                /// <para>+0800</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The timeout period for a single task execution in seconds. Valid values: 60 to 7200. Default value: 3600.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The custom variable key-value pairs passed to the blueprint task. The value is a JSON object where values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;workspace&quot;:&quot;default-workspace&quot;,&quot;env&quot;:&quot;prod&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            /// <summary>
            /// <para>The list of cron timed scheduling blueprints.</para>
            /// </summary>
            [NameInMap("cron")]
            [Validation(Required=false)]
            public List<GetMissionResponseBodyBlueprintCron> Cron { get; set; }
            public class GetMissionResponseBodyBlueprintCron : TeaModel {
                /// <summary>
                /// <para>The concurrent execution policy. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>skip: Skips the current trigger if the previous task is not completed.</description></item>
                /// <item><description>queue: Queues the task for execution.
                /// Default value: skip.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The standard cron expression. The minimum trigger interval is 5 minutes, and the length cannot exceed 256 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 9 * * *</para>
                /// </summary>
                [NameInMap("cronExpression")]
                [Validation(Required=false)]
                public string CronExpression { get; set; }

                /// <summary>
                /// <para>The trigger delay time in seconds. Valid values: 0 to 86400. Default value: 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <para>The description of the blueprint. The length cannot exceed 512 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Periodically checks the health status of core services daily and outputs an inspection report</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the blueprint. The length cannot exceed 255 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily health inspection</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>Specifies whether the blueprint is enabled.</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The unique identifier of the blueprint. It must be unique within the current mission and be 1 to 64 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cron-daily-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The task scheduling priority. Valid values: 1 to 10. A larger value indicates a higher priority. Default value: 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The execution instruction (prompt) passed to the digital employee when the task is triggered. The length cannot exceed 65,536 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Check the error logs and latency metrics of core services over the past 24 hours, and output an inspection summary</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>Reserved field. Not currently supported. Specifies whether to trigger execution immediately after creation or enabling. Do not use this field.</para>
                /// </summary>
                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <para>The scheduling time zone in the ±HHMM format. Default value: +0800.</para>
                /// 
                /// <b>Example:</b>
                /// <para>+0800</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <para>The timeout period for a single task execution in seconds. Valid values: 60 to 7200. Default value: 3600.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The custom variable key-value pairs passed to the blueprint task. The value is a JSON object where values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;workspace&quot;:&quot;default-workspace&quot;,&quot;env&quot;:&quot;prod&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            /// <summary>
            /// <para>The list of event-triggered blueprints based on log or workspace events.</para>
            /// </summary>
            [NameInMap("event")]
            [Validation(Required=false)]
            public List<GetMissionResponseBodyBlueprintEvent> Event { get; set; }
            public class GetMissionResponseBodyBlueprintEvent : TeaModel {
                /// <summary>
                /// <para>The concurrent execution control policy for event triggers. Settings:</para>
                /// <list type="bullet">
                /// <item><description>skip: skips the current trigger if the number of nodes in concurrent execution reaches maxConcurrency.</description></item>
                /// <item><description>queue: does not queue the node currently and will execute as a direct trigger.
                /// Default value: skip.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The event aggregation debounce time window in seconds. Valid values: 60 to 3600. Default value: 300.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("debounceSeconds")]
                [Validation(Required=false)]
                public int? DebounceSeconds { get; set; }

                /// <summary>
                /// <para>The description of the blueprint. The length cannot exceed 512 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Periodically checks the health status of core services daily and outputs an inspection report</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the blueprint. The length cannot exceed 255 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily health inspection</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>Specifies whether the blueprint is enabled.</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The unique identifier of the blueprint. It must be unique within the current mission and be 1 to 64 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>event-daily-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The name of the Simple Log Service (SLS) Logstore to which the event source belongs. This parameter must be specified together with project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>service-error-logstore</para>
                /// </summary>
                [NameInMap("logstore")]
                [Validation(Required=false)]
                public string Logstore { get; set; }

                /// <summary>
                /// <para>The maximum number of concurrent event-triggered tasks. Valid values: 1 to 100. Default value: 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("maxConcurrency")]
                [Validation(Required=false)]
                public int? MaxConcurrency { get; set; }

                /// <summary>
                /// <para>The task scheduling priority. Valid values: 1 to 10. A larger value indicates a higher priority. Default value: 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The name of the Simple Log Service (SLS) project to which the event source belongs. This parameter must be specified together with logstore.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ops-log-project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The execution instruction (prompt) passed to the digital employee when the task is triggered. The length cannot exceed 65,536 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Check the error logs and latency metrics of core services over the past 24 hours, and output an inspection summary</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>The SPL statement for event filtering. It must start with an asterisk (*) and use pipe filtering (for example, * | where level = &quot;ERROR&quot;). If this parameter is left empty, all events are forwarded.</para>
                /// 
                /// <b>Example:</b>
                /// <list type="bullet">
                /// <item><description>| where level = &quot;ERROR&quot;</description></item>
                /// </list>
                /// </summary>
                [NameInMap("spl")]
                [Validation(Required=false)]
                public string Spl { get; set; }

                /// <summary>
                /// <para>The task timeout period in seconds. Valid values: 60 to 7200. Default value: 3600. Automatic event triggers do not currently enforce timeout cancellation based on this value. It is only used to check the time window for incomplete tasks when manually triggered through RunMissionTask.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The custom variable key-value pairs passed to the blueprint task. The value is a JSON object where values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;workspace&quot;:&quot;default-workspace&quot;,&quot;env&quot;:&quot;prod&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

                /// <summary>
                /// <para>The name of the observable workspace to which the listened events belong. You can specify this parameter alone or in combination with project or logstore.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default-workspace</para>
                /// </summary>
                [NameInMap("workspace")]
                [Validation(Required=false)]
                public string Workspace { get; set; }

            }

        }

        /// <summary>
        /// <para>The runtime configuration of the mission.</para>
        /// </summary>
        [NameInMap("configuration")]
        [Validation(Required=false)]
        public GetMissionResponseBodyConfiguration Configuration { get; set; }
        public class GetMissionResponseBodyConfiguration : TeaModel {
            /// <summary>
            /// <para>Reserved field. Not currently supported. The maximum credit quota for the mission. Currently, this value is only saved and echoed back, and does not trigger quota interception. Do not rely on this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("credits")]
            [Validation(Required=false)]
            public int? Credits { get; set; }

            /// <summary>
            /// <para>The user-defined extended configuration key-value pairs. The value is a JSON object where values only support strings. The platform only persistently saves and echoes back the configuration without parsing the specific content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;reportLanguage&quot;:&quot;zh-CN&quot;}</para>
            /// </summary>
            [NameInMap("customConfig")]
            [Validation(Required=false)]
            public Dictionary<string, object> CustomConfig { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable login-free share links for task report artifacts.</para>
            /// </summary>
            [NameInMap("enableShareToken")]
            [Validation(Required=false)]
            public bool? EnableShareToken { get; set; }

            /// <summary>
            /// <para>The JSON string for model configuration. It supports specifying provider and modelId (which must be provided in pairs), as well as inference parameters such as temperature, maxTokens, contextWindow, enableThinking, thinkingBudget, preserveThinking, and reasoningEffort.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;provider&quot;:&quot;qwen&quot;,&quot;modelId&quot;:&quot;qwen3-max&quot;,&quot;temperature&quot;:0.3}</para>
            /// </summary>
            [NameInMap("modelConfig")]
            [Validation(Required=false)]
            public string ModelConfig { get; set; }

            /// <summary>
            /// <para>The execution plan description of the mission in Markdown text. This parameter is optional and is used to guide task execution after configuration. If it is not empty, the length must be 256 to 40,960 bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <h1>Daily inspection plan</h1>
            /// <ol>
            /// <item><description>Check the error rate and latency changes of core services in the target workspace over the past 24 hours.</description></item>
            /// <item><description>Summarize anomaly alerts, locate the root cause, generate an inspection report, and send it to the notification channel.</description></item>
            /// </ol>
            /// </summary>
            [NameInMap("plan")]
            [Validation(Required=false)]
            public string Plan { get; set; }

        }

        /// <summary>
        /// <para>The creation time of the mission in ISO 8601 UTC format (YYYY-MM-DDTHH:mm:ssZ).</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-06-01T08:00:00Z</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The description of the mission.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Automatically checks the health status of core services daily and summarizes alerts</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the associated digital employee.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ops-bot</para>
        /// </summary>
        [NameInMap("digitalEmployeeName")]
        [Validation(Required=false)]
        public string DigitalEmployeeName { get; set; }

        /// <summary>
        /// <para>The display name of the mission.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Daily inspection task</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>Indicates whether the mission is enabled.</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The name of the mission. The name can contain lowercase letters, digits, hyphens (-), and underscores (_). It must start with a lowercase letter or a digit and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>daily-ops-mission</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The task notification configuration of the mission, including the list of CloudMonitor notification recipient IDs (the total number of recipients excluding connectors cannot exceed 10) and the IM connector receiving targets.</para>
        /// </summary>
        [NameInMap("notification")]
        [Validation(Required=false)]
        public GetMissionResponseBodyNotification Notification { get; set; }
        public class GetMissionResponseBodyNotification : TeaModel {
            /// <summary>
            /// <para>Reserved field. This field is not currently supported. The voice call notification channel is disabled. Do not use this field.</para>
            /// </summary>
            [NameInMap("call")]
            [Validation(Required=false)]
            public List<string> Call { get; set; }

            /// <summary>
            /// <para>The notification receiving target mapping grouped by IM platform identifier. The identifier is in lowercase and supports dingtalk, feishu, lark, wecom, slack, and msteams.</para>
            /// </summary>
            [NameInMap("connector")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> Connector { get; set; }

            /// <summary>
            /// <para>Reserved field. This field is not currently supported. The contact group notification channel is not active. Do not use this field.</para>
            /// </summary>
            [NameInMap("contactGroup")]
            [Validation(Required=false)]
            public List<string> ContactGroup { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor DingTalk chatbot IDs.</para>
            /// </summary>
            [NameInMap("dingtalk")]
            [Validation(Required=false)]
            public List<string> Dingtalk { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor contact IDs. Each contact must have an email address configured.</para>
            /// </summary>
            [NameInMap("email")]
            [Validation(Required=false)]
            public List<string> Email { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor Lark chatbot IDs.</para>
            /// </summary>
            [NameInMap("feishu")]
            [Validation(Required=false)]
            public List<string> Feishu { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor Slack chatbot IDs.</para>
            /// </summary>
            [NameInMap("slack")]
            [Validation(Required=false)]
            public List<string> Slack { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor contact IDs. Each contact must have a phone number configured.</para>
            /// </summary>
            [NameInMap("sms")]
            [Validation(Required=false)]
            public List<string> Sms { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor custom alert webhook IDs.</para>
            /// </summary>
            [NameInMap("webhook")]
            [Validation(Required=false)]
            public List<string> Webhook { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor WeCom chatbot IDs.</para>
            /// </summary>
            [NameInMap("wechat")]
            [Validation(Required=false)]
            public List<string> Wechat { get; set; }

        }

        /// <summary>
        /// <para>The notification policy configuration for the mission, including the event routing region, workspace, and human-in-the-loop (HIL) notification channels.</para>
        /// </summary>
        [NameInMap("notificationPolicy")]
        [Validation(Required=false)]
        public GetMissionResponseBodyNotificationPolicy NotificationPolicy { get; set; }
        public class GetMissionResponseBodyNotificationPolicy : TeaModel {
            /// <summary>
            /// <para>The mapping of human-in-the-loop (HIL) interactive card recipients grouped by IM platform identifier. The identifiers are in lowercase and support dingtalk, feishu, lark, wecom, slack, and msteams.</para>
            /// </summary>
            [NameInMap("hilChannels")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> HilChannels { get; set; }

            /// <summary>
            /// <para>The ID of the region associated with the notification policy. You must specify this parameter together with workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The name of the observability workspace associated with the notification policy. You must specify this parameter together with region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default-workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0E5B3C2A-1D4F-4A6B-8C9D-7E1F2A3B4C5D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The last update time of the mission in ISO 8601 UTC format (YYYY-MM-DDTHH:mm:ssZ).</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-06-01T08:00:00Z</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

        /// <summary>
        /// <para>The custom variable key-value pairs at the mission level. This is a JSON object where the values are strings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;workspace&quot;:&quot;default-workspace&quot;,&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("variables")]
        [Validation(Required=false)]
        public Dictionary<string, object> Variables { get; set; }

    }

}

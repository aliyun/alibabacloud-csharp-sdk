// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateMissionRequest : TeaModel {
        /// <summary>
        /// <para>The execution blueprint of the long-term mission. You can configure Cron schedules or event triggers. Omit the calendar schedule configuration or pass an empty list.</para>
        /// </summary>
        [NameInMap("blueprint")]
        [Validation(Required=false)]
        public CreateMissionRequestBlueprint Blueprint { get; set; }
        public class CreateMissionRequestBlueprint : TeaModel {
            /// <summary>
            /// <para>The reserved list of calendar schedule blueprints. When creating a mission, omit this field or pass an empty list. Non-empty lists will be rejected. Sub-field examples are provided to demonstrate the format of the reserved model.</para>
            /// </summary>
            [NameInMap("calendar")]
            [Validation(Required=false)]
            public List<CreateMissionRequestBlueprintCalendar> Calendar { get; set; }
            public class CreateMissionRequestBlueprintCalendar : TeaModel {
                /// <summary>
                /// <para>The concurrent execution policy of the calendar blueprint. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The trigger delay for the calendar schedule. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <para>The description of the calendar blueprint. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Summarizes the error rate of core services daily</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the calendar blueprint. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Calendar inspection</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The identifier of the calendar blueprint. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>calendar-daily-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The scheduling priority of the calendar blueprint. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The execution instruction intended for the digital employee upon a calendar trigger. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Check the error logs of core services and summarize exceptions</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>The recurrence rule expression for the calendar schedule. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FREQ=DAILY</para>
                /// </summary>
                [NameInMap("rrule")]
                [Validation(Required=false)]
                public string Rrule { get; set; }

                /// <summary>
                /// <para>The immediate trigger flag for the calendar schedule. Reserved field. Omit calendar when creating a task.</para>
                /// </summary>
                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <para>The time zone for the calendar schedule. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>+0800</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <para>The task timeout setting for the calendar blueprint, in seconds. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The task variables for the calendar blueprint. Reserved field. Omit calendar when creating a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;reportFormat&quot;:&quot;summary&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            /// <summary>
            /// <para>The list of execution blueprints triggered by Cron expressions.</para>
            /// </summary>
            [NameInMap("cron")]
            [Validation(Required=false)]
            public List<CreateMissionRequestBlueprintCron> Cron { get; set; }
            public class CreateMissionRequestBlueprintCron : TeaModel {
                /// <summary>
                /// <para>The processing policy when the previous run is still executing upon a Cron trigger. skip indicates skipping the current run, and queue indicates queuing the current run.</para>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The Cron expression that controls the trigger time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 9 * * *</para>
                /// </summary>
                [NameInMap("cronExpression")]
                [Validation(Required=false)]
                public string CronExpression { get; set; }

                /// <summary>
                /// <para>The additional waiting time from the scheduled trigger time, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <para>The description of the Cron blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Checks the service error rate on a daily schedule</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the Cron blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily scheduled inspection</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The unique identifier of the Cron blueprint in the current mission.</para>
                /// 
                /// <b>Example:</b>
                /// <para>daily-cron</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The scheduling priority of the Cron task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The execution instruction passed to the digital employee after the scheduled trigger.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Summarize service errors from the past day and highlight abnormal trends</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>Specifies whether the Cron schedule requests an immediate execution.</para>
                /// </summary>
                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <para>The UTC offset used to interpret the Cron expression, in the format of ±HHMM.</para>
                /// 
                /// <b>Example:</b>
                /// <para>+0800</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <para>The execution timeout setting for a single Cron task, in seconds. Valid values: 60 to 7200.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The custom key-value pairs passed to the Cron blueprint task. Use a JSON object with string values.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;reportFormat&quot;:&quot;summary&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            /// <summary>
            /// <para>The list of execution blueprints triggered by events from an observability workspace or logstore.</para>
            /// </summary>
            [NameInMap("event")]
            [Validation(Required=false)]
            public List<CreateMissionRequestBlueprintEvent> Event { get; set; }
            public class CreateMissionRequestBlueprintEvent : TeaModel {
                /// <summary>
                /// <para>The concurrency control policy for event triggers. skip indicates skipping the current trigger when maxConcurrency is reached.</para>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The waiting time to aggregate subsequent events after the first event enters the pending state, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("debounceSeconds")]
                [Validation(Required=false)]
                public int? DebounceSeconds { get; set; }

                /// <summary>
                /// <para>The description of the event blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Summarizes service exceptions when error logs are received</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the event blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Error log analysis</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The unique identifier of the event blueprint in the current mission.</para>
                /// 
                /// <b>Example:</b>
                /// <para>error-event</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The name of the Simple Log Service Logstore that serves as the event source. Specify this parameter together with project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test-logstore</para>
                /// </summary>
                [NameInMap("logstore")]
                [Validation(Required=false)]
                public string Logstore { get; set; }

                /// <summary>
                /// <para>The maximum number of tasks allowed to execute concurrently for the same event blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("maxConcurrency")]
                [Validation(Required=false)]
                public int? MaxConcurrency { get; set; }

                /// <summary>
                /// <para>The scheduling priority of the event task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The name of the Simple Log Service project to which the event source logstore belongs. Specify this parameter together with logstore.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test-project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The execution instruction passed to the digital employee after the event is triggered.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Analyze the received error logs and provide an exception summary</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>The SPL filter expression executed before event forwarding. It must start with an asterisk (*), and you can use pipes to add filter conditions. If left empty, all events are forwarded.</para>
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
                /// <para>The task execution timeout setting, in seconds. Valid values: 60 to 7200. For manual triggers, this value is used to calculate the time window for checking incomplete tasks.</para>
                /// 
                /// <b>Example:</b>
                /// <para>600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The custom key-value pairs passed to the event blueprint task. Use a JSON object with string values.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;reportFormat&quot;:&quot;summary&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

                /// <summary>
                /// <para>The name of the observability workspace for the event source. If project and logstore are not specified, provide workspace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ws</para>
                /// </summary>
                [NameInMap("workspace")]
                [Validation(Required=false)]
                public string Workspace { get; set; }

            }

        }

        /// <summary>
        /// <para>The runtime configuration of the long-term mission, including the execution plan, model parameters, and custom configurations.</para>
        /// </summary>
        [NameInMap("configuration")]
        [Validation(Required=false)]
        public CreateMissionRequestConfiguration Configuration { get; set; }
        public class CreateMissionRequestConfiguration : TeaModel {
            /// <summary>
            /// <para>The reserved credit quota configuration. The entered integer will be saved.</para>
            /// 
            /// <b>Example:</b>
            /// <para>99</para>
            /// </summary>
            [NameInMap("credits")]
            [Validation(Required=false)]
            public int? Credits { get; set; }

            /// <summary>
            /// <para>The user-defined runtime configuration. Pass a JSON object with string values. The system saves the configuration content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;reportLanguage&quot;:&quot;zh-CN&quot;}</para>
            /// </summary>
            [NameInMap("customConfig")]
            [Validation(Required=false)]
            public Dictionary<string, object> CustomConfig { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable a login-free sharing link for task report artifacts.</para>
            /// </summary>
            [NameInMap("enableShareToken")]
            [Validation(Required=false)]
            public bool? EnableShareToken { get; set; }

            /// <summary>
            /// <para>The JSON string for model configuration. When specifying a model, provide both provider and modelId. Alternatively, you can provide only inference parameters such as temperature.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;temperature&quot;:0.3}</para>
            /// </summary>
            [NameInMap("modelConfig")]
            [Validation(Required=false)]
            public string ModelConfig { get; set; }

            /// <summary>
            /// <para>The plan description that guides task execution. Markdown is supported. If not empty, provide 256 to 40,960 bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <h1>Daily inspection plan</h1>
            /// <ol>
            /// <item><description>Summarize the error rate, request latency, and availability of core services over the past day, and list the time periods when exceptions occurred by service.</description></item>
            /// <item><description>Verify the impact scope of exceptions based on monitoring trends and corresponding logs, and record confirmed phenomena and information that requires further investigation.</description></item>
            /// <item><description>Compile the inspection summary, write the findings, involved services, and subsequent investigation items into the report, and send the summary through the configured notification channels</description></item>
            /// </ol>
            /// </summary>
            [NameInMap("plan")]
            [Validation(Required=false)]
            public string Plan { get; set; }

        }

        /// <summary>
        /// <para>The description of the long-term mission.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Checks the service error rate daily and summarizes exceptions</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the digital employee responsible for executing the long-term mission. The system verifies that the digital employee is in an available state during creation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-employee</para>
        /// </summary>
        [NameInMap("digitalEmployeeName")]
        [Validation(Required=false)]
        public string DigitalEmployeeName { get; set; }

        /// <summary>
        /// <para>The display name of the long-term mission in the user interface.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Daily service inspection</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The enabled status of the long-term task. When using an event-triggered blueprint, the task in the creation request must be enabled.</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The name of the long-term mission, used to identify the mission. It must start with a lowercase letter or a digit, and can contain lowercase letters, digits, hyphens, and underscores. Maximum length: 64 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>daily-check</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The notification target configuration for a long-term task, including target identifiers for each channel and IM Connector receiving targets.</para>
        /// </summary>
        [NameInMap("notification")]
        [Validation(Required=false)]
        public CreateMissionRequestNotification Notification { get; set; }
        public class CreateMissionRequestNotification : TeaModel {
            /// <summary>
            /// <para>The list of voice notification targets. Omit this configuration when creating a task.</para>
            /// </summary>
            [NameInMap("call")]
            [Validation(Required=false)]
            public List<string> Call { get; set; }

            /// <summary>
            /// <para>The IM Connector notification targets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;slack&quot;:[{&quot;id&quot;:&quot;U0DEMO001&quot;,&quot;targetType&quot;:&quot;user&quot;}]}</para>
            /// </summary>
            [NameInMap("connector")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> Connector { get; set; }

            /// <summary>
            /// <para>The list of contact group notification targets. Omit this configuration when creating a task.</para>
            /// </summary>
            [NameInMap("contactGroup")]
            [Validation(Required=false)]
            public List<string> ContactGroup { get; set; }

            /// <summary>
            /// <para>The list of notification targets for the DingTalk channel.</para>
            /// </summary>
            [NameInMap("dingtalk")]
            [Validation(Required=false)]
            public List<string> Dingtalk { get; set; }

            /// <summary>
            /// <para>The list of notification targets for the email channel.</para>
            /// </summary>
            [NameInMap("email")]
            [Validation(Required=false)]
            public List<string> Email { get; set; }

            /// <summary>
            /// <para>The list of notification targets for the Lark channel.</para>
            /// </summary>
            [NameInMap("feishu")]
            [Validation(Required=false)]
            public List<string> Feishu { get; set; }

            /// <summary>
            /// <para>The list of notification targets for the Slack channel.</para>
            /// </summary>
            [NameInMap("slack")]
            [Validation(Required=false)]
            public List<string> Slack { get; set; }

            /// <summary>
            /// <para>The list of notification targets for the text message channel.</para>
            /// </summary>
            [NameInMap("sms")]
            [Validation(Required=false)]
            public List<string> Sms { get; set; }

            /// <summary>
            /// <para>The list of notification targets for the webhook channel.</para>
            /// </summary>
            [NameInMap("webhook")]
            [Validation(Required=false)]
            public List<string> Webhook { get; set; }

            /// <summary>
            /// <para>The list of notification targets for the WeCom channel.</para>
            /// </summary>
            [NameInMap("wechat")]
            [Validation(Required=false)]
            public List<string> Wechat { get; set; }

        }

        /// <summary>
        /// <para>The notification policy for the long-term task. You can associate it with the region of a workspace and set the recipients for human-in-the-loop notifications.</para>
        /// </summary>
        [NameInMap("notificationPolicy")]
        [Validation(Required=false)]
        public CreateMissionRequestNotificationPolicy NotificationPolicy { get; set; }
        public class CreateMissionRequestNotificationPolicy : TeaModel {
            /// <summary>
            /// <para>The HIL IM notification channels.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;slack&quot;:[{&quot;id&quot;:&quot;U0DEMO001&quot;,&quot;targetType&quot;:&quot;user&quot;}]}</para>
            /// </summary>
            [NameInMap("hilChannels")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> HilChannels { get; set; }

            /// <summary>
            /// <para>The region ID associated with the notification policy. This must be specified when configuring a workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The name of the observability workspace associated with the notification policy. This must be specified when configuring a region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The custom key-value pairs at the long-term task level. Use a JSON object with string values. You can configure workspace or project to specify the observability context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;reportFormat&quot;:&quot;summary&quot;,&quot;Message&quot;:&quot;api success&quot;,&quot;source&quot;:&quot;console&quot;}</para>
        /// </summary>
        [NameInMap("variables")]
        [Validation(Required=false)]
        public Dictionary<string, object> Variables { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetAddonAlertTemplatesResponseBody : TeaModel {
        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>7B8C9281-2EF4-4E5C-91A3-6CA31415A8F0</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of add-on alert rule templates. Each element corresponds to an alert rule.</para>
        /// </summary>
        [NameInMap("rules")]
        [Validation(Required=false)]
        public List<GetAddonAlertTemplatesResponseBodyRules> Rules { get; set; }
        public class GetAddonAlertTemplatesResponseBodyRules : TeaModel {
            /// <summary>
            /// <para>The annotations of the alert rule. Both keys and values are strings, which are used to supplement information such as alert descriptions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;summary&quot;:&quot;Scrape target unreachable&quot;}</para>
            /// </summary>
            [NameInMap("annotations")]
            [Validation(Required=false)]
            public Dictionary<string, string> Annotations { get; set; }

            /// <summary>
            /// <para>The duration for which the alert condition must be continuously met.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5m</para>
            /// </summary>
            [NameInMap("duration")]
            [Validation(Required=false)]
            public string Duration { get; set; }

            /// <summary>
            /// <para>The name of the group to which the alert rule belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>infra_targets</para>
            /// </summary>
            [NameInMap("group")]
            [Validation(Required=false)]
            public string Group { get; set; }

            /// <summary>
            /// <para>The labels of the alert rule. Both keys and values are strings, which can be used to filter rules.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;team&quot;:&quot;platform&quot;}</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public Dictionary<string, string> Labels { get; set; }

            /// <summary>
            /// <para>The severity level of the alert rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>P4</para>
            /// </summary>
            [NameInMap("level")]
            [Validation(Required=false)]
            public string Level { get; set; }

            /// <summary>
            /// <para>The message content in the alert rule template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Scrape target unreachable for 5 consecutive minutes</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The name of the alert rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>InstanceDown</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The PromQL expression used to determine whether the alert condition is met.</para>
            /// 
            /// <b>Example:</b>
            /// <para>up == 0</para>
            /// </summary>
            [NameInMap("promQL")]
            [Validation(Required=false)]
            public string PromQL { get; set; }

        }

    }

}

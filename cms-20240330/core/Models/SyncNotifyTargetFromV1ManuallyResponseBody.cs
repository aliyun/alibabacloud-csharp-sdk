// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class SyncNotifyTargetFromV1ManuallyResponseBody : TeaModel {
        /// <summary>
        /// <para>The synchronization results of notification recipients, including the merge results and conflict records for contacts, contact groups, custom webhooks, notification robots, and duty schedules.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public SyncNotifyTargetFromV1ManuallyResponseBodyData Data { get; set; }
        public class SyncNotifyTargetFromV1ManuallyResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The contact group conflicts detected during this synchronization. The key is the contact group identifier <c>identifier</c>, and the value is the list of conflict records for the identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;group1&quot;:[{&quot;identifier&quot;:&quot;group1&quot;,&quot;name&quot;:&quot;O&amp;M contact group&quot;,&quot;source&quot;:&quot;OBS&quot;},{&quot;identifier&quot;:&quot;group1&quot;,&quot;name&quot;:&quot;group1&quot;,&quot;source&quot;:&quot;CMS&quot;}]}</para>
            /// </summary>
            [NameInMap("conflictContactGroups")]
            [Validation(Required=false)]
            public Dictionary<string, List<MergeContactGroup>> ConflictContactGroups { get; set; }

            /// <summary>
            /// <para>The contact conflicts detected during this synchronization. The key is the contact identifier <c>identifier</c>, and the value is the list of conflict records for the identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;contact1&quot;:[{&quot;identifier&quot;:&quot;contact1&quot;,&quot;name&quot;:&quot;John ARMS&quot;,&quot;source&quot;:&quot;ARMS&quot;},{&quot;identifier&quot;:&quot;contact1&quot;,&quot;name&quot;:&quot;John SLS&quot;,&quot;source&quot;:&quot;SLS&quot;}]}</para>
            /// </summary>
            [NameInMap("conflictContacts")]
            [Validation(Required=false)]
            public Dictionary<string, List<MergeContact>> ConflictContacts { get; set; }

            /// <summary>
            /// <para>The identifier conflicts of duty schedules. The key is the duty schedule identifier <c>identifier</c>, and the value is the list of source schedules that share the same identifier with existing schedules in CloudMonitor 2.0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ops-oncall&quot;:[{&quot;identifier&quot;:&quot;ops-oncall&quot;,&quot;name&quot;:&quot;ops-oncall&quot;,&quot;source&quot;:&quot;CMS&quot;}]}</para>
            /// </summary>
            [NameInMap("conflictDuties")]
            [Validation(Required=false)]
            public Dictionary<string, List<MergeOncallSchedule>> ConflictDuties { get; set; }

            /// <summary>
            /// <para>The notification robot conflicts detected during this synchronization. The key is the configuration identifier <c>identifier</c>, and the value is the list of conflict-related records for the identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;robot-demo-1&quot;:[{&quot;identifier&quot;:&quot;robot-demo-1&quot;,&quot;name&quot;:&quot;Cloud monitoring alert robot&quot;,&quot;source&quot;:&quot;OBS&quot;},{&quot;identifier&quot;:&quot;robot-demo-1&quot;,&quot;name&quot;:&quot;ARMS alert robot&quot;,&quot;source&quot;:&quot;ARMS&quot;}]}</para>
            /// </summary>
            [NameInMap("conflictRobots")]
            [Validation(Required=false)]
            public Dictionary<string, List<MergeRobot>> ConflictRobots { get; set; }

            /// <summary>
            /// <para>The custom webhook conflicts detected during this synchronization. The key is the configuration identifier <c>identifier</c>, and the value is the list of conflict-related records for the identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;webhook1&quot;:[{&quot;identifier&quot;:&quot;webhook1&quot;,&quot;name&quot;:&quot;Cloud monitoring alert callback&quot;,&quot;source&quot;:&quot;OBS&quot;},{&quot;identifier&quot;:&quot;webhook1&quot;,&quot;name&quot;:&quot;ARMS alert callback&quot;,&quot;source&quot;:&quot;ARMS&quot;}]}</para>
            /// </summary>
            [NameInMap("conflictWebhooks")]
            [Validation(Required=false)]
            public Dictionary<string, List<MergeWebhook>> ConflictWebhooks { get; set; }

            /// <summary>
            /// <para>The list of contact groups merged into CloudMonitor 2.0 during this synchronization.</para>
            /// </summary>
            [NameInMap("mergedContactGroups")]
            [Validation(Required=false)]
            public List<MergeContactGroup> MergedContactGroups { get; set; }

            /// <summary>
            /// <para>The list of contacts merged into CloudMonitor 2.0 during this synchronization.</para>
            /// </summary>
            [NameInMap("mergedContacts")]
            [Validation(Required=false)]
            public List<MergeContact> MergedContacts { get; set; }

            /// <summary>
            /// <para>The list of duty schedules generated for CloudMonitor 2.0 during this synchronization.</para>
            /// </summary>
            [NameInMap("mergedDuties")]
            [Validation(Required=false)]
            public List<MergeOncallSchedule> MergedDuties { get; set; }

            /// <summary>
            /// <para>The list of notification robots merged into CloudMonitor 2.0 during this synchronization.</para>
            /// </summary>
            [NameInMap("mergedRobots")]
            [Validation(Required=false)]
            public List<MergeRobot> MergedRobots { get; set; }

            /// <summary>
            /// <para>The list of custom webhooks merged into CloudMonitor 2.0 during this synchronization.</para>
            /// </summary>
            [NameInMap("mergedWebhooks")]
            [Validation(Required=false)]
            public List<MergeWebhook> MergedWebhooks { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>A6F2C4D1-9A13-4D23-8B67-1A2B3C4D5E6F</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

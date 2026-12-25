// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class IncidentTimelineForView : TeaModel {
        /// <summary>
        /// <para>The type of status change.</para>
        /// </summary>
        [NameInMap("changeType")]
        [Validation(Required=false)]
        public string ChangeType { get; set; }

        /// <summary>
        /// <para>The content of the timeline event.</para>
        /// </summary>
        [NameInMap("content")]
        [Validation(Required=false)]
        public object Content { get; set; }

        /// <summary>
        /// <para>The unique identifier of the incident.</para>
        /// </summary>
        [NameInMap("incidentUuid")]
        [Validation(Required=false)]
        public string IncidentUuid { get; set; }

        /// <summary>
        /// <para>Information about the operator.</para>
        /// </summary>
        [NameInMap("operator")]
        [Validation(Required=false)]
        public ContactForIncidentView Operator { get; set; }

        /// <summary>
        /// <para>The UNIX timestamp when the timeline event occurred.</para>
        /// </summary>
        [NameInMap("time")]
        [Validation(Required=false)]
        public long? Time { get; set; }

        /// <summary>
        /// <para>The unique identifier of the timeline record.</para>
        /// </summary>
        [NameInMap("timelineUuid")]
        [Validation(Required=false)]
        public string TimelineUuid { get; set; }

        /// <summary>
        /// <para>The title of the timeline event.</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The type of the timeline event.</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The user ID.</para>
        /// </summary>
        [NameInMap("userId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>The workspace.</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictScope : TeaModel {
        /// <summary>
        /// <para>The list of object types, which is fixed to CONTACT, CONTACT_GROUP, ALERT_ROBOT, and WEBHOOK, returned as a string array and excluding on-call schedules.</para>
        /// </summary>
        [NameInMap("objectTypes")]
        [Validation(Required=false)]
        public List<string> ObjectTypes { get; set; }

        /// <summary>
        /// <para>The Boolean value that indicates whether a consistent snapshot is guaranteed during detection. For the current phase, an instantaneous snapshot for the entire account is not guaranteed, and the read start and end times are provided separately.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("snapshotConsistentAcrossDetection")]
        [Validation(Required=false)]
        public bool? SnapshotConsistentAcrossDetection { get; set; }

        /// <summary>
        /// <para>The list of source systems, which is fixed to CMS and ARMS and returned as a string array.</para>
        /// </summary>
        [NameInMap("sourceSystems")]
        [Validation(Required=false)]
        public List<string> SourceSystems { get; set; }

        /// <summary>
        /// <para>The target system, which is fixed to OBS and represents the reference object for CMS 2.0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OBS</para>
        /// </summary>
        [NameInMap("targetSystem")]
        [Validation(Required=false)]
        public string TargetSystem { get; set; }

        /// <summary>
        /// <para>The Boolean value that indicates whether to filter by workspace. For the current phase, this is fixed to the full account scope and is not filtered by workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("workspaceFiltered")]
        [Validation(Required=false)]
        public bool? WorkspaceFiltered { get; set; }

    }

}

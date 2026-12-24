// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class UpdateTagsShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The language of the returned message. Set the value to zh for Chinese or en for English. Explicitly specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The region where the data management center of Cloud Threat Detection and Response (CTDR) is located. Use cn-hangzhou for the Chinese mainland and ap-southeast-1 for regions outside China.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The remark for this tag update.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alert review completed</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The UID of the member accounts specified when the administrator switches to the member accounts perspective.</para>
        /// 
        /// <b>Example:</b>
        /// <para>113091674488****</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

        /// <summary>
        /// <para>The operation perspective. A value of 0 indicates the current account, and a value of 1 indicates all accounts in the enterprise.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("RoleType")]
        [Validation(Required=false)]
        public int? RoleType { get; set; }

        /// <summary>
        /// <para>The list of custom tags to be retained after the update. The service removes leading and trailing spaces, empty tags, and duplicates. Passing an empty list clears the custom tags of the target.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public string TagsShrink { get; set; }

        /// <summary>
        /// <para>The association information of the target. When updating entity tags, pass a JSON object string containing incident_uuid to specify the incident to which the entity belongs. If the associated incident is missing, the entity tags are not updated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;incident_uuid&quot;:&quot;85ea4241-798f-4684-a876-65d4f0c3****&quot;}</para>
        /// </summary>
        [NameInMap("TargetRelation")]
        [Validation(Required=false)]
        public string TargetRelation { get; set; }

        /// <summary>
        /// <para>The object type associated with the label. alert indicates alerting, incident indicates an event, and entity indicates an entity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>entity</para>
        /// </summary>
        [NameInMap("TargetType")]
        [Validation(Required=false)]
        public string TargetType { get; set; }

        /// <summary>
        /// <para>The UUID of the object whose tags are to be updated. Specify the UUID of the alert, incident, or entity based on TargetType.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a2d7c854df624c2aa5ec7f34a1b3****</para>
        /// </summary>
        [NameInMap("TargetUuid")]
        [Validation(Required=false)]
        public string TargetUuid { get; set; }

    }

}

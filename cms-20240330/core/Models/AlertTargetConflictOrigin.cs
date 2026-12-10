// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictOrigin : TeaModel {
        /// <summary>
        /// <para>The modification time in ISO 8601 format, including the time zone. This is not the synchronization completion time and can be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:00:02+08:00</para>
        /// </summary>
        [NameInMap("gmtModified")]
        [Validation(Required=false)]
        public string GmtModified { get; set; }

        /// <summary>
        /// <para>The original business identifier of the origin, which is saved and returned as-is for newly detected objects without masking. The physical row ID is not returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cms-contact-1001</para>
        /// </summary>
        [NameInMap("identifier")]
        [Validation(Required=false)]
        public string Identifier { get; set; }

        /// <summary>
        /// <para>The original name of the origin, which is saved and returned as-is for newly detected objects without masking and displayed as plain text.</para>
        /// 
        /// <b>Example:</b>
        /// <para>On-call contact</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The origin type of the independent or derived object, such as DIRECT_WEBHOOK or CONTACT_CALLBACK.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CMS_CONTACT</para>
        /// </summary>
        [NameInMap("originKind")]
        [Validation(Required=false)]
        public string OriginKind { get; set; }

    }

}

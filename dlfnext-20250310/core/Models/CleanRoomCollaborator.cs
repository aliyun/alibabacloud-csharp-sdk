// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomCollaborator : TeaModel {
        /// <summary>
        /// <para>The unique alias of the participant in the Clean Room, which also serves as the database prefix for referencing assets in analytical SQL statements (<participant alias>.<asset alias>).</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_a</para>
        /// </summary>
        [NameInMap("alias")]
        [Validation(Required=false)]
        public string Alias { get; set; }

        /// <summary>
        /// <para>The time when the participant record was created. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689600000</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>The ARN of the caller principal that invited or added the participant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:root</para>
        /// </summary>
        [NameInMap("createdBy")]
        [Validation(Required=false)]
        public string CreatedBy { get; set; }

        /// <summary>
        /// <para>The role of the participant. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CREATOR: The creator.</description></item>
        /// <item><description>COLLABORATOR: The collaborator.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>COLLABORATOR</para>
        /// </summary>
        [NameInMap("role")]
        [Validation(Required=false)]
        public string Role { get; set; }

        /// <summary>
        /// <para>The current join status of the participant. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>INVITED: The participant is invited and pending to join.</description></item>
        /// <item><description>JOINED: The participant has joined.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>JOINED</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account to which the participant belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public long? TenantId { get; set; }

        /// <summary>
        /// <para>The time when the participant status was last updated. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735693200000</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

        /// <summary>
        /// <para>The ARN of the caller principal that last updated the participant record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::9876543210987654:root</para>
        /// </summary>
        [NameInMap("updatedBy")]
        [Validation(Required=false)]
        public string UpdatedBy { get; set; }

    }

}

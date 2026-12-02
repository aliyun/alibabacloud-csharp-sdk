// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QuerySmsAuthorizationLetterShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of authorization letter IDs.</para>
        /// </summary>
        [NameInMap("AuthorizationLetterIdList")]
        [Validation(Required=false)]
        public string AuthorizationLetterIdListShrink { get; set; }

        /// <summary>
        /// <para>The unified social credit code of the authorizing party. The length cannot exceed 150 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9****************A</para>
        /// </summary>
        [NameInMap("OrganizationCode")]
        [Validation(Required=false)]
        public string OrganizationCode { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The signature name. If the authorization scope includes multiple signatures when you create the authorization letter, the authorization letters that contain this signature are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cainiao Network</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

        /// <summary>
        /// <para>The review status of the authorization letter, which is related to the signature review status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>INT</b>: Pending review. The authorization letter is created and enters the review process after you submit a signature application.</description></item>
        /// <item><description><b>PASSED</b>: Approved. When a signature in the authorized signature scope of the authorization letter is approved, the status of the authorization letter changes to PASSED.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PASSED</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The availability status of the authorization letter, which is related to the validity period of the authorization letter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>VALID</b>: Available. The authorization letter is within its validity period.</description></item>
        /// <item><description><b>INVALID</b>: Unavailable. The authorization letter has expired.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>VALID</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}

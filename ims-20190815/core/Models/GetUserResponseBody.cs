// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class GetUserResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4507D1CD-526A-4E2B-A1E2-3AB045D1EE0B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The information about the Resource Access Management (RAM) user.</para>
        /// </summary>
        [NameInMap("User")]
        [Validation(Required=false)]
        public GetUserResponseBodyUser User { get; set; }
        public class GetUserResponseBodyUser : TeaModel {
            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is a cloud computing engineer.</para>
            /// </summary>
            [NameInMap("Comments")]
            [Validation(Required=false)]
            public string Comments { get; set; }

            /// <summary>
            /// <para>The time when the Resource Access Management (RAM) user was created.</para>
            /// <para>The format is RFC 3339 (UTC). Example: 2020-10-12T09:12:00Z.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-10-12T09:12:00Z</para>
            /// </summary>
            [NameInMap("CreateDate")]
            [Validation(Required=false)]
            public string CreateDate { get; set; }

            /// <summary>
            /// <para>The display name of the Resource Access Management (RAM) user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The electron mailbox of the Resource Access Management (RAM) user.</para>
            /// <remarks>
            /// <para>This parameter applies only to the China site.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:alice@example.com">alice@example.com</a></para>
            /// </summary>
            [NameInMap("Email")]
            [Validation(Required=false)]
            public string Email { get; set; }

            /// <summary>
            /// <para>The time of the last console logon of the Resource Access Management (RAM) user.</para>
            /// <para>The format is RFC 3339 (UTC). Example: 2020-10-12T09:12:00Z.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-10-12T09:12:00Z</para>
            /// </summary>
            [NameInMap("LastLoginDate")]
            [Validation(Required=false)]
            public string LastLoginDate { get; set; }

            /// <summary>
            /// <para>The mobile phone number of the Resource Access Management (RAM) user.</para>
            /// <remarks>
            /// <para>This parameter applies only to the China site.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>86-1868888****</para>
            /// </summary>
            [NameInMap("MobilePhone")]
            [Validation(Required=false)]
            public string MobilePhone { get; set; }

            /// <summary>
            /// <para>The synchronization type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Manual: The Resource Access Management (RAM) user is manually created in RAM.</description></item>
            /// <item><description>SCIM: The Resource Access Management (RAM) user is created through synchronization via the System for Cross-domain Identity Management protocol.</description></item>
            /// <item><description>CloudSSO: The user is created through CloudSSO synchronization.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CloudSSO</para>
            /// </summary>
            [NameInMap("ProvisionType")]
            [Validation(Required=false)]
            public string ProvisionType { get; set; }

            [NameInMap("Tags")]
            [Validation(Required=false)]
            public GetUserResponseBodyUserTags Tags { get; set; }
            public class GetUserResponseBodyUserTags : TeaModel {
                [NameInMap("Tag")]
                [Validation(Required=false)]
                public List<GetUserResponseBodyUserTagsTag> Tag { get; set; }
                public class GetUserResponseBodyUserTagsTag : TeaModel {
                    [NameInMap("TagKey")]
                    [Validation(Required=false)]
                    public string TagKey { get; set; }

                    [NameInMap("TagValue")]
                    [Validation(Required=false)]
                    public string TagValue { get; set; }

                }

            }

            /// <summary>
            /// <para>The time when the Resource Access Management (RAM) user was updated.</para>
            /// <para>The format is RFC 3339 (UTC). Example: 2020-10-13T07:39:22Z.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-10-13T07:39:22Z</para>
            /// </summary>
            [NameInMap("UpdateDate")]
            [Validation(Required=false)]
            public string UpdateDate { get; set; }

            /// <summary>
            /// <para>The ID of the Resource Access Management (RAM) user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20732900249392****</para>
            /// </summary>
            [NameInMap("UserId")]
            [Validation(Required=false)]
            public string UserId { get; set; }

            /// <summary>
            /// <para>The name of the Resource Access Management (RAM) user, which is the prefix of the logon name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

            /// <summary>
            /// <para>The logon name of the Resource Access Management (RAM) user.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:test@example.onaliyun.com">test@example.onaliyun.com</a></para>
            /// </summary>
            [NameInMap("UserPrincipalName")]
            [Validation(Required=false)]
            public string UserPrincipalName { get; set; }

        }

    }

}

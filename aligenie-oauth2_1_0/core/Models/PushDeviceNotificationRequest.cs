// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AliGenieoauth2_1_0.Models
{
    public class PushDeviceNotificationRequest : TeaModel {
        /// <summary>
        /// <para>Identity information.</para>
        /// </summary>
        [NameInMap("TenantInfo")]
        [Validation(Required=false)]
        public PushDeviceNotificationRequestTenantInfo TenantInfo { get; set; }
        public class PushDeviceNotificationRequestTenantInfo : TeaModel {
            /// <summary>
            /// <para>Cat Spirit application ID obtained after creating an application in [Developer Platform - Skill Applications].</para>
            /// 
            /// <b>Example:</b>
            /// <para>12797******304102</para>
            /// </summary>
            [NameInMap("SubjectId")]
            [Validation(Required=false)]
            public string SubjectId { get; set; }

        }

        /// <summary>
        /// <para>Input parameter object for message push.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public PushDeviceNotificationRequestBody Body { get; set; }
        public class PushDeviceNotificationRequestBody : TeaModel {
            /// <summary>
            /// <para>Entity key</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1923792******8R7392</para>
            /// </summary>
            [NameInMap("EncodeKey")]
            [Validation(Required=false)]
            public string EncodeKey { get; set; }

            /// <summary>
            /// <para>Entity type</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROJECT_ID</para>
            /// </summary>
            [NameInMap("EncodeType")]
            [Validation(Required=false)]
            public string EncodeType { get; set; }

            /// <summary>
            /// <para>Debug flag</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("IsDebug")]
            [Validation(Required=false)]
            public bool? IsDebug { get; set; }

            /// <summary>
            /// <para>Message template ID obtained when applying for a message template on the Tmall Genie application platform.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2iU81*****G9elJ</para>
            /// </summary>
            [NameInMap("MessageTemplateId")]
            [Validation(Required=false)]
            public string MessageTemplateId { get; set; }

            /// <summary>
            /// <para>Organization identifier. This parameter is required only when the push type is XX_UNION_XX. If you obtain MAOJING device or user identifiers through multiple channels and need interoperability among them, you must request an organization from the platform. After approval, the platform will assign an organization identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>29837******2938</para>
            /// </summary>
            [NameInMap("OrganizationId")]
            [Validation(Required=false)]
            public string OrganizationId { get; set; }

            /// <summary>
            /// <para>Placeholder information. For example, if the template is [Hello, {nick}!], this can be: {&quot;nick&quot;:&quot;Sweetie&quot;}.</para>
            /// </summary>
            [NameInMap("PlaceHolder")]
            [Validation(Required=false)]
            public Dictionary<string, string> PlaceHolder { get; set; }

            /// <summary>
            /// <para>Target information for message push.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("SendTarget")]
            [Validation(Required=false)]
            public PushDeviceNotificationRequestBodySendTarget SendTarget { get; set; }
            public class PushDeviceNotificationRequestBodySendTarget : TeaModel {
                /// <summary>
                /// <para>The identity value corresponding to the push target type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2VpiDQ6aMjxz******Eo7r6e08oIVZ3fKrm5TyEfY=</para>
                /// </summary>
                [NameInMap("TargetIdentity")]
                [Validation(Required=false)]
                public string TargetIdentity { get; set; }

                /// <summary>
                /// <para>The target type for push, used to obtain the corresponding device type.<br>DEVICE_UNION_ID: Device unionId<br>DEVICE_OPEN_ID: Device openId</para>
                /// 
                /// <b>Example:</b>
                /// <para>DEVICE_OPEN_ID</para>
                /// </summary>
                [NameInMap("TargetType")]
                [Validation(Required=false)]
                public string TargetType { get; set; }

            }

        }

    }

}

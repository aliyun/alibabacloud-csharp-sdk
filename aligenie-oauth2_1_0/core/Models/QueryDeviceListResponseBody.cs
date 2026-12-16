// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AliGenieoauth2_1_0.Models
{
    public class QueryDeviceListResponseBody : TeaModel {
        /// <summary>
        /// <para>Device List</para>
        /// </summary>
        [NameInMap("DeviceList")]
        [Validation(Required=false)]
        public List<QueryDeviceListResponseBodyDeviceList> DeviceList { get; set; }
        public class QueryDeviceListResponseBodyDeviceList : TeaModel {
            /// <summary>
            /// <para>Device image URL</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://XXXXXX">https://XXXXXX</a></para>
            /// </summary>
            [NameInMap("DeviceIconUrl")]
            [Validation(Required=false)]
            public string DeviceIconUrl { get; set; }

            /// <summary>
            /// <para>Device name</para>
            /// 
            /// <b>Example:</b>
            /// <para>CC10电池版</para>
            /// </summary>
            [NameInMap("DeviceName")]
            [Validation(Required=false)]
            public string DeviceName { get; set; }

            /// <summary>
            /// <para>UUID</para>
            /// 
            /// <b>Example:</b>
            /// <para>jMR2********ojVJXk=</para>
            /// </summary>
            [NameInMap("DeviceOpenId")]
            [Validation(Required=false)]
            public string DeviceOpenId { get; set; }

            /// <summary>
            /// <para>List of device UnionId information</para>
            /// </summary>
            [NameInMap("DeviceUnionIds")]
            [Validation(Required=false)]
            public List<QueryDeviceListResponseBodyDeviceListDeviceUnionIds> DeviceUnionIds { get; set; }
            public class QueryDeviceListResponseBodyDeviceListDeviceUnionIds : TeaModel {
                /// <summary>
                /// <para>Organization ID</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456</para>
                /// </summary>
                [NameInMap("OrganizationId")]
                [Validation(Required=false)]
                public string OrganizationId { get; set; }

                /// <summary>
                /// <para>UnionId</para>
                /// 
                /// <b>Example:</b>
                /// <para>cJwXrIut3zIgcKyCiS7aKMAiEiE</para>
                /// </summary>
                [NameInMap("UnionId")]
                [Validation(Required=false)]
                public string UnionId { get; set; }

            }

            [NameInMap("Model")]
            [Validation(Required=false)]
            public string Model { get; set; }

            /// <summary>
            /// <para>Status: 1 for online, 0 for offline</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Online")]
            [Validation(Required=false)]
            public string Online { get; set; }

        }

        /// <summary>
        /// <para>Entity key</para>
        /// 
        /// <b>Example:</b>
        /// <para>125****0946</para>
        /// </summary>
        [NameInMap("EncodeKey")]
        [Validation(Required=false)]
        public string EncodeKey { get; set; }

        /// <summary>
        /// <para>Entity Type</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROJECT_ID</para>
        /// </summary>
        [NameInMap("EncodeType")]
        [Validation(Required=false)]
        public string EncodeType { get; set; }

        /// <summary>
        /// <para>Request ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>0EC7*726E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

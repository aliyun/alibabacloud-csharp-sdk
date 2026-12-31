// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Push20261118.Models
{
    public class QueryDeviceInfoResponseBody : TeaModel {
        [NameInMap("DeviceInfo")]
        [Validation(Required=false)]
        public QueryDeviceInfoResponseBodyDeviceInfo DeviceInfo { get; set; }
        public class QueryDeviceInfoResponseBodyDeviceInfo : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>user_10086</para>
            /// </summary>
            [NameInMap("Account")]
            [Validation(Required=false)]
            public string Account { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>alias_demo</para>
            /// </summary>
            [NameInMap("Alias")]
            [Validation(Required=false)]
            public string Alias { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Samsung</para>
            /// </summary>
            [NameInMap("Brand")]
            [Validation(Required=false)]
            public string Brand { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>e2b19f0842094578a123456789abcdef</para>
            /// </summary>
            [NameInMap("DeviceId")]
            [Validation(Required=false)]
            public string DeviceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>fcm***89a</para>
            /// </summary>
            [NameInMap("DeviceToken")]
            [Validation(Required=false)]
            public string DeviceToken { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>ANDROID</para>
            /// </summary>
            [NameInMap("DeviceType")]
            [Validation(Required=false)]
            public string DeviceType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2026-12-30T08:00:00Z</para>
            /// </summary>
            [NameInMap("LastOnlineTime")]
            [Validation(Required=false)]
            public string LastOnlineTime { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>SM-S928B</para>
            /// </summary>
            [NameInMap("Model")]
            [Validation(Required=false)]
            public string Model { get; set; }

            [NameInMap("Online")]
            [Validation(Required=false)]
            public bool? Online { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1380000****</para>
            /// </summary>
            [NameInMap("PhoneNumber")]
            [Validation(Required=false)]
            public string PhoneNumber { get; set; }

            [NameInMap("PushEnabled")]
            [Validation(Required=false)]
            public bool? PushEnabled { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>vip_user,sg_region</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public string Tags { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>9998B3CC-ED9E-4CB3-A8FB-DCC61296BFBC</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

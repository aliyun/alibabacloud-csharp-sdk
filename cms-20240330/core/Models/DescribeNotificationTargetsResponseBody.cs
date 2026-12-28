// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DescribeNotificationTargetsResponseBody : TeaModel {
        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>81A7C20D-CED4-2B35-A518-6D7E92407483</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of notification targets returned in this query. Each target includes an identifier, a display name, and a list of channels.</para>
        /// </summary>
        [NameInMap("targets")]
        [Validation(Required=false)]
        public List<DescribeNotificationTargetsResponseBodyTargets> Targets { get; set; }
        public class DescribeNotificationTargetsResponseBodyTargets : TeaModel {
            /// <summary>
            /// <para>The list of notification channels returned in this query. If <c>channelType</c> is specified, only channels of that type are returned for each target.</para>
            /// </summary>
            [NameInMap("channels")]
            [Validation(Required=false)]
            public List<DescribeNotificationTargetsResponseBodyTargetsChannels> Channels { get; set; }
            public class DescribeNotificationTargetsResponseBodyTargetsChannels : TeaModel {
                /// <summary>
                /// <para>The notification address of the channel. Email channels return email addresses, SMS and call channels return phone numbers, and webhook channels return webhook URLs.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="mailto:ops@example.com">ops@example.com</a></para>
                /// </summary>
                [NameInMap("address")]
                [Validation(Required=false)]
                public string Address { get; set; }

                /// <summary>
                /// <para>The type of the channel. The valid values are the same as the enum values of the <c>channelType</c> request parameter.</para>
                /// 
                /// <b>Example:</b>
                /// <para>EMAIL</para>
                /// </summary>
                [NameInMap("channelType")]
                [Validation(Required=false)]
                public string ChannelType { get; set; }

                /// <summary>
                /// <para>Indicates whether the channel address is verified. This field is returned only for email, SMS, and call channels. A value of <c>true</c> indicates that the address is verified. A value of <c>false</c> indicates that the address is not verified.</para>
                /// </summary>
                [NameInMap("verified")]
                [Validation(Required=false)]
                public bool? Verified { get; set; }

            }

            /// <summary>
            /// <para>The identifier of the notification target. You can use this value to specify the receiving target when sending notifications.</para>
            /// 
            /// <b>Example:</b>
            /// <para>opscontact</para>
            /// </summary>
            [NameInMap("identifier")]
            [Validation(Required=false)]
            public string Identifier { get; set; }

            /// <summary>
            /// <para>The display name of the notification target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Operations Duty</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The number of notification targets returned in this request, which is equal to the number of elements in <c>targets</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}

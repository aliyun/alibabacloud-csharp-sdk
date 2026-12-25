// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DescribeNotificationTargetsResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>81A7C20D-CED4-2B35-A518-6D7E92407483</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("targets")]
        [Validation(Required=false)]
        public List<DescribeNotificationTargetsResponseBodyTargets> Targets { get; set; }
        public class DescribeNotificationTargetsResponseBodyTargets : TeaModel {
            [NameInMap("channels")]
            [Validation(Required=false)]
            public List<DescribeNotificationTargetsResponseBodyTargetsChannels> Channels { get; set; }
            public class DescribeNotificationTargetsResponseBodyTargetsChannels : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para><a href="mailto:ops@example.com">ops@example.com</a></para>
                /// </summary>
                [NameInMap("address")]
                [Validation(Required=false)]
                public string Address { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>EMAIL</para>
                /// </summary>
                [NameInMap("channelType")]
                [Validation(Required=false)]
                public string ChannelType { get; set; }

                [NameInMap("verified")]
                [Validation(Required=false)]
                public bool? Verified { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>opscontact</para>
            /// </summary>
            [NameInMap("identifier")]
            [Validation(Required=false)]
            public string Identifier { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>运维值班</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeLoginBaseConfigsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of logon configuration details.</para>
        /// </summary>
        [NameInMap("BaseConfigs")]
        [Validation(Required=false)]
        public List<DescribeLoginBaseConfigsResponseBodyBaseConfigs> BaseConfigs { get; set; }
        public class DescribeLoginBaseConfigsResponseBodyBaseConfigs : TeaModel {
            /// <summary>
            /// <para>The common logon account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1582318****</para>
            /// </summary>
            [NameInMap("Account")]
            [Validation(Required=false)]
            public string Account { get; set; }

            /// <summary>
            /// <para>The end time of the common logon time period. The time is in the HH:mm format, which indicates a daily time period in the 24-hour clock.</para>
            /// 
            /// <b>Example:</b>
            /// <para>07:00</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The common logon IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.XX.XX</para>
            /// </summary>
            [NameInMap("Ip")]
            [Validation(Required=false)]
            public string Ip { get; set; }

            /// <summary>
            /// <para>The common logon location.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BeiJing</para>
            /// </summary>
            [NameInMap("Location")]
            [Validation(Required=false)]
            public string Location { get; set; }

            /// <summary>
            /// <para>The remark of the configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The start time of the common logon time period. The time is in the HH:mm format, which indicates a daily time period in the 24-hour clock.</para>
            /// 
            /// <b>Example:</b>
            /// <para>08:00</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The list of details about the servers to which the rule applies.</para>
            /// </summary>
            [NameInMap("TargetList")]
            [Validation(Required=false)]
            public List<DescribeLoginBaseConfigsResponseBodyBaseConfigsTargetList> TargetList { get; set; }
            public class DescribeLoginBaseConfigsResponseBodyBaseConfigsTargetList : TeaModel {
                /// <summary>
                /// <para>The UUID of the server or the ID of the server group to which the rule applies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0011ea53-738c-4bff-93be-ce6a1cc9****</para>
                /// </summary>
                [NameInMap("Target")]
                [Validation(Required=false)]
                public string Target { get; set; }

                /// <summary>
                /// <para>The selection mode of the assets to which the rule applies. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>uuid</b>: Adds a single asset.</description></item>
                /// <item><description><b>groupId</b>: Adds assets by server group.</description></item>
                /// <item><description><b>global</b>: Adds all assets.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>uuid</para>
                /// </summary>
                [NameInMap("TargetType")]
                [Validation(Required=false)]
                public string TargetType { get; set; }

            }

            /// <summary>
            /// <para>The total number of servers.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

            /// <summary>
            /// <para>The number of servers to which the rule applies.</para>
            /// 
            /// <b>Example:</b>
            /// <para>13</para>
            /// </summary>
            [NameInMap("UuidCount")]
            [Validation(Required=false)]
            public int? UuidCount { get; set; }

        }

        /// <summary>
        /// <para>The page number of the current paging in a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The number of logon configurations to return on each page during paging in a paged query. Default value: <b>20</b>, which indicates that 20 logon configurations are displayed on each page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2C2D4B3C-0524-17B1-93D2-DA50119F4E1E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of returned logon configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}

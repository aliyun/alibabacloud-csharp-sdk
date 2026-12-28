// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateSiteMonitorRequest : TeaModel {
        /// <summary>
        /// <para>The target address to monitor. Specify a URL, domain name, or IP address based on the probing protocol of the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("address")]
        [Validation(Required=false)]
        public string Address { get; set; }

        /// <summary>
        /// <para>The custom probing schedule, which specifies the probing days of the week, start and end hours, and time zone.</para>
        /// </summary>
        [NameInMap("customSchedule")]
        [Validation(Required=false)]
        public UpdateSiteMonitorRequestCustomSchedule CustomSchedule { get; set; }
        public class UpdateSiteMonitorRequestCustomSchedule : TeaModel {
            /// <summary>
            /// <para>The list of day numbers of the week when probes are executed.</para>
            /// </summary>
            [NameInMap("days")]
            [Validation(Required=false)]
            public List<int?> Days { get; set; }

            /// <summary>
            /// <para>The end hour of the probing period, using the time zone specified by timeZone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9</para>
            /// </summary>
            [NameInMap("endHour")]
            [Validation(Required=false)]
            public int? EndHour { get; set; }

            /// <summary>
            /// <para>The start hour of the probing period, using the time zone specified by timeZone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("startHour")]
            [Validation(Required=false)]
            public int? StartHour { get; set; }

            /// <summary>
            /// <para>The time zone of the probing schedule, used to interpret startHour and endHour.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Asia/Shanghai</para>
            /// </summary>
            [NameInMap("timeZone")]
            [Validation(Required=false)]
            public string TimeZone { get; set; }

        }

        /// <summary>
        /// <para>The time interval between two consecutive probes. Values from 1 to 60 are interpreted as minutes, and values from 1000 to 60000 are interpreted as milliseconds. Available values in milliseconds are subject to account permissions and probe types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("interval")]
        [Validation(Required=false)]
        public int? Interval { get; set; }

        /// <summary>
        /// <para>The unit of the probing interval. min indicates minutes, and ms indicates milliseconds. When updating interval, the server determines the actual unit based on its value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>min</para>
        /// </summary>
        [NameInMap("intervalUnit")]
        [Validation(Required=false)]
        public string IntervalUnit { get; set; }

        /// <summary>
        /// <para>The list of detection points used to perform probes. Each item describes the city, carrier, and network type of a detection point.</para>
        /// </summary>
        [NameInMap("ispCities")]
        [Validation(Required=false)]
        public List<UpdateSiteMonitorRequestIspCities> IspCities { get; set; }
        public class UpdateSiteMonitorRequestIspCities : TeaModel {
            /// <summary>
            /// <para>The code of the city where the detection point is located.</para>
            /// 
            /// <b>Example:</b>
            /// <para>571</para>
            /// </summary>
            [NameInMap("city")]
            [Validation(Required=false)]
            public string City { get; set; }

            /// <summary>
            /// <para>The code of the carrier to which the detection point belongs. isp and city are used together to match detection points.</para>
            /// 
            /// <b>Example:</b>
            /// <para>464</para>
            /// </summary>
            [NameInMap("isp")]
            [Validation(Required=false)]
            public string Isp { get; set; }

            /// <summary>
            /// <para>The network type of the detection point, such as IDC (data center), LASTMILE (last mile), and MOBILE (mobile network). Available types depend on the detection point and task type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IDC</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The extended configuration corresponding to the probing protocol, passed as a JSON string. The supported configuration items vary depending on the probing protocol of the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;http_method&quot;:&quot;get&quot;}</para>
        /// </summary>
        [NameInMap("option")]
        [Validation(Required=false)]
        public string Option { get; set; }

        /// <summary>
        /// <para>The updated name of the site monitoring task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_with_api_v2</para>
        /// </summary>
        [NameInMap("taskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

    }

}

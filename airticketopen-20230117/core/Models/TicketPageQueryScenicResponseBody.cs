// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TicketPageQueryScenicResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TicketPageQueryScenicResponseBodyData Data { get; set; }
        public class TicketPageQueryScenicResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of scenic spots.</para>
            /// </summary>
            [NameInMap("Scenics")]
            [Validation(Required=false)]
            public List<TicketPageQueryScenicResponseBodyDataScenics> Scenics { get; set; }
            public class TicketPageQueryScenicResponseBodyDataScenics : TeaModel {
                /// <summary>
                /// <para>The address of the scenic spot.</para>
                /// 
                /// <b>Example:</b>
                /// <para>No. 1, Longjing Road, Xihu District, Hangzhou</para>
                /// </summary>
                [NameInMap("Address")]
                [Validation(Required=false)]
                public string Address { get; set; }

                /// <summary>
                /// <para>The city where the scenic spot is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hangzhou</para>
                /// </summary>
                [NameInMap("City")]
                [Validation(Required=false)]
                public string City { get; set; }

                /// <summary>
                /// <para>The country where the scenic spot is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>China</para>
                /// </summary>
                [NameInMap("Country")]
                [Validation(Required=false)]
                public string Country { get; set; }

                /// <summary>
                /// <para>The description of the scenic spot.</para>
                /// 
                /// <b>Example:</b>
                /// <para>National 5A-level tourist attraction</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The list of image URLs for the scenic spot.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;<a href="https://example.com/img1.jpg%22%5D">https://example.com/img1.jpg&quot;]</a></para>
                /// </summary>
                [NameInMap("Images")]
                [Validation(Required=false)]
                public List<string> Images { get; set; }

                /// <summary>
                /// <para>The latitude of the scenic spot. The number of decimal places is consistent with the upstream.</para>
                /// 
                /// <b>Example:</b>
                /// <para>31.138026</para>
                /// </summary>
                [NameInMap("Latitude")]
                [Validation(Required=false)]
                public double? Latitude { get; set; }

                /// <summary>
                /// <para>The level of the scenic spot.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AAAAA</para>
                /// </summary>
                [NameInMap("Level")]
                [Validation(Required=false)]
                public string Level { get; set; }

                /// <summary>
                /// <para>The longitude of the scenic spot. The number of decimal places is consistent with the upstream.</para>
                /// 
                /// <b>Example:</b>
                /// <para>121.658793</para>
                /// </summary>
                [NameInMap("Longitude")]
                [Validation(Required=false)]
                public double? Longitude { get; set; }

                /// <summary>
                /// <para>The name of the scenic spot.</para>
                /// 
                /// <b>Example:</b>
                /// <para>West Lake Scenic Area</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The opening hours of the scenic spot. No fixed format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>08:00-17:30</para>
                /// </summary>
                [NameInMap("OpeningTime")]
                [Validation(Required=false)]
                public string OpeningTime { get; set; }

                /// <summary>
                /// <para>The contact phone number of the scenic spot.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0571-12345678</para>
                /// </summary>
                [NameInMap("Phone")]
                [Validation(Required=false)]
                public string Phone { get; set; }

                /// <summary>
                /// <para>The preferential policy of the scenic spot, in JSON string format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;type&quot;:&quot;Children&quot;,&quot;typeDesc&quot;:&quot;Children aged 3 (inclusive) to 11 (inclusive) are eligible for discounted tickets&quot;},{&quot;type&quot;:&quot;Senior citizens&quot;,&quot;typeDesc&quot;:&quot;Visitors aged 65 (inclusive) and above are eligible for discounted tickets&quot;}]</para>
                /// </summary>
                [NameInMap("PreferentialPolicy")]
                [Validation(Required=false)]
                public string PreferentialPolicy { get; set; }

                /// <summary>
                /// <para>The province where the scenic spot is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhejiang Province</para>
                /// </summary>
                [NameInMap("Province")]
                [Validation(Required=false)]
                public string Province { get; set; }

                /// <summary>
                /// <para>The recommended duration for visiting the scenic spot.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1 day</para>
                /// </summary>
                [NameInMap("ResidenceTime")]
                [Validation(Required=false)]
                public string ResidenceTime { get; set; }

                /// <summary>
                /// <para>The ID of the scenic spot.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456</para>
                /// </summary>
                [NameInMap("ScenicId")]
                [Validation(Required=false)]
                public long? ScenicId { get; set; }

                /// <summary>
                /// <para>The time zone where the scenic spot is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Asia/Shanghai</para>
                /// </summary>
                [NameInMap("Timezone")]
                [Validation(Required=false)]
                public string Timezone { get; set; }

            }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalSize")]
            [Validation(Required=false)]
            public long? TotalSize { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ScenicIdInvalid</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ScenicId is invalid</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>51593418-8C73-5E47-8BA8-3F1D4A00CC0B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}

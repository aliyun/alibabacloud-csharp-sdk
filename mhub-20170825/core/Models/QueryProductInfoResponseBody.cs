// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mhub20170825.Models
{
    public class QueryProductInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the project.</para>
        /// </summary>
        [NameInMap("ProductInfo")]
        [Validation(Required=false)]
        public QueryProductInfoResponseBodyProductInfo ProductInfo { get; set; }
        public class QueryProductInfoResponseBodyProductInfo : TeaModel {
            /// <summary>
            /// <para>The time when the application was created, in UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-12-02T09:50:01Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The brief description of the project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>endpoint for ecs: kangaroo-xuanji-cn-hangzhou-ecs-console-mirror-0(i-bp1fs84ua5zw4aljdlh1)</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The Base64 string of the icon image.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Base64 string of the icon image</para>
            /// </summary>
            [NameInMap("EncodedIcon")]
            [Validation(Required=false)]
            public string EncodedIcon { get; set; }

            /// <summary>
            /// <para>The name of the icon image.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Icon name</para>
            /// </summary>
            [NameInMap("IconName")]
            [Validation(Required=false)]
            public string IconName { get; set; }

            /// <summary>
            /// <para>The industry ID. Valid values:
            ///      * 0: Social Networking
            ///      * 1: Photo and Video
            ///      * 2: Productivity
            ///      * 3: Lifestyle
            ///      * 4: Food and Drink
            ///      * 5: Utilities
            ///      * 6: Entertainment
            ///      * 7: Games
            ///      * 8: Kids
            ///      * 9: Education
            ///      * 10: Newsstand
            ///      * 11: Health and Fitness
            ///      * 12: Travel
            ///      * 13: Music
            ///      * 14: Sports
            ///      * 15: Business
            ///      * 16: News
            ///      * 17: Finance
            ///      * 18: Reference
            ///      * 19: Navigation
            ///      * 20: Medical
            ///      * 21: Books
            ///      * 22: Weather
            ///      * 23: AIoT</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IndustryId")]
            [Validation(Required=false)]
            public int? IndustryId { get; set; }

            /// <summary>
            /// <para>The name of the project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>My Project</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The platforms of the applications in the project, including Android and iOS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>linux/amd64</para>
            /// </summary>
            [NameInMap("Platforms")]
            [Validation(Required=false)]
            public string Platforms { get; set; }

            /// <summary>
            /// <para>The ID of the project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3910360</para>
            /// </summary>
            [NameInMap("ProductId")]
            [Validation(Required=false)]
            public int? ProductId { get; set; }

            /// <summary>
            /// <para>Indicates whether the project is read-only.</para>
            /// <remarks>
            /// <para>This field is used in specific scenarios and can be ignored if not needed.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Readonly")]
            [Validation(Required=false)]
            public bool? Readonly { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>126D4DDD-05A5-49B1-B18C-39C4A929BFB2</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

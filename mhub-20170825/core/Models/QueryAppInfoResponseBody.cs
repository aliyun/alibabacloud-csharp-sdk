// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mhub20170825.Models
{
    public class QueryAppInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The basic information about the application.</para>
        /// </summary>
        [NameInMap("AppInfo")]
        [Validation(Required=false)]
        public QueryAppInfoResponseBodyAppInfo AppInfo { get; set; }
        public class QueryAppInfoResponseBodyAppInfo : TeaModel {
            /// <summary>
            /// <para>The AppKey that uniquely identifies the application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("AppKey")]
            [Validation(Required=false)]
            public string AppKey { get; set; }

            /// <summary>
            /// <para>The name of the application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>My application</para>
            /// </summary>
            [NameInMap("AppName")]
            [Validation(Required=false)]
            public string AppName { get; set; }

            /// <summary>
            /// <para>The bundle ID of the iOS application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>com.test.ios</para>
            /// </summary>
            [NameInMap("BundleId")]
            [Validation(Required=false)]
            public string BundleId { get; set; }

            /// <summary>
            /// <para>Indicates whether the developer push certificate in the push configuration is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("CertDevelopAvail")]
            [Validation(Required=false)]
            public bool? CertDevelopAvail { get; set; }

            /// <summary>
            /// <para>The expiration time of the push developer certificate, in UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-12-16T06:25:52Z</para>
            /// </summary>
            [NameInMap("CertDevelopExpiration")]
            [Validation(Required=false)]
            public string CertDevelopExpiration { get; set; }

            /// <summary>
            /// <para>Indicates whether the production push certificate in the push configuration is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("CertProductAvail")]
            [Validation(Required=false)]
            public bool? CertProductAvail { get; set; }

            /// <summary>
            /// <para>The expiration time of the push production certificate, in UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-12-16T06:25:52Z</para>
            /// </summary>
            [NameInMap("CertProductExpiration")]
            [Validation(Required=false)]
            public string CertProductExpiration { get; set; }

            /// <summary>
            /// <para>The time when the application was created, in UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-12-16T06:25:52Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cn</para>
            /// </summary>
            [NameInMap("DataRegion")]
            [Validation(Required=false)]
            public string DataRegion { get; set; }

            /// <summary>
            /// <para>The Base64-encoded string of the icon image.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Base64-encoded string of the icon image</para>
            /// </summary>
            [NameInMap("EncodedIcon")]
            [Validation(Required=false)]
            public string EncodedIcon { get; set; }

            /// <summary>
            /// <para>The industry ID. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Social.</description></item>
            /// <item><description>1: Photo and Video.</description></item>
            /// <item><description>2: Productivity.</description></item>
            /// <item><description>3: Lifestyle.</description></item>
            /// <item><description>4: Food and Drink.</description></item>
            /// <item><description>5: Utilities.</description></item>
            /// <item><description>6: Entertainment.</description></item>
            /// <item><description>7: Games.</description></item>
            /// <item><description>8: Kids.</description></item>
            /// <item><description>9: Education.</description></item>
            /// <item><description>10: Newspapers and Magazines.</description></item>
            /// <item><description>11: Health and Fitness.</description></item>
            /// <item><description>12: Travel.</description></item>
            /// <item><description>13: Music.</description></item>
            /// <item><description>14: Sports.</description></item>
            /// <item><description>15: Business.</description></item>
            /// <item><description>16: News.</description></item>
            /// <item><description>17: Finance.</description></item>
            /// <item><description>18: Reference.</description></item>
            /// <item><description>19: Navigation.</description></item>
            /// <item><description>20: Medical.</description></item>
            /// <item><description>21: Books.</description></item>
            /// <item><description>22: Weather.</description></item>
            /// <item><description>23: Smart IoT.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IndustryId")]
            [Validation(Required=false)]
            public int? IndustryId { get; set; }

            /// <summary>
            /// <para>The package name of the Android application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>com.test.android</para>
            /// </summary>
            [NameInMap("PackageName")]
            [Validation(Required=false)]
            public string PackageName { get; set; }

            /// <summary>
            /// <para>The ID of the workspace to which the application belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234</para>
            /// </summary>
            [NameInMap("ProductId")]
            [Validation(Required=false)]
            public long? ProductId { get; set; }

            /// <summary>
            /// <para>Indicates whether the application is in a read-only state.</para>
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

            /// <summary>
            /// <para>The status of the application. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Normal.</description></item>
            /// <item><description>-1: Soft deleted.</description></item>
            /// <item><description>-2: Permanently deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The type of the application. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: iOS.</description></item>
            /// <item><description>2: Android.</description></item>
            /// <item><description>8: Mobi web.</description></item>
            /// <item><description>9: Mobi mobile.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public int? Type { get; set; }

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

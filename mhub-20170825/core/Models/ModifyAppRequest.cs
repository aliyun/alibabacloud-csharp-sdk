// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mhub20170825.Models
{
    public class ModifyAppRequest : TeaModel {
        /// <summary>
        /// <para>The AppKey of the application, which uniquely identifies the application in API requests.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("AppKey")]
        [Validation(Required=false)]
        public string AppKey { get; set; }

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
        /// <para>The Base64-encoded string of the image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Base64-encoded string of the image</para>
        /// </summary>
        [NameInMap("EncodedIcon")]
        [Validation(Required=false)]
        public string EncodedIcon { get; set; }

        /// <summary>
        /// <para>The ID of the industry. Valid values:  </para>
        /// <pre><c> * 0: social
        ///  * 1: photography and videography
        ///  * 2: productivity
        ///  * 3: lifestyle
        ///  * 4: food and drink
        ///  * 5: utilities
        ///  * 6: entertainment
        ///  * 7: games
        ///  * 8: kids
        ///  * 9: education
        ///  * 10: newspapers and magazines
        ///  * 11: health and fitness
        ///  * 12: travel
        ///  * 13: music
        ///  * 14: sports
        ///  * 15: business
        ///  * 16: news
        ///  * 17: finance
        ///  * 18: reference
        ///  * 19: navigation
        ///  * 20: medical
        ///  * 21: books
        ///  * 22: weather
        ///  * 23: smart IoT
        /// </c></pre>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("IndustryId")]
        [Validation(Required=false)]
        public int? IndustryId { get; set; }

        /// <summary>
        /// <para>The name of the application.</para>
        /// 
        /// <b>Example:</b>
        /// <para>My application</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The package name of the Android application.</para>
        /// 
        /// <b>Example:</b>
        /// <para>com.test.android</para>
        /// </summary>
        [NameInMap("PackageName")]
        [Validation(Required=false)]
        public string PackageName { get; set; }

    }

}

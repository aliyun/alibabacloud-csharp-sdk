// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mhub20170825.Models
{
    public class CreateAppRequest : TeaModel {
        /// <summary>
        /// <para>The bundle ID of the iOS application. This parameter is required when you create an iOS application.</para>
        /// 
        /// <b>Example:</b>
        /// <para>com.test.ios</para>
        /// </summary>
        [NameInMap("BundleId")]
        [Validation(Required=false)]
        public string BundleId { get; set; }

        /// <summary>
        /// <para>Specifies whether the cross-border compliance prompt is confirmed. You must set this parameter to true when you create an application in a non-cn region.</para>
        /// </summary>
        [NameInMap("ComplianceConfirmed")]
        [Validation(Required=false)]
        public bool? ComplianceConfirmed { get; set; }

        /// <summary>
        /// <para>The data region of the application, such as cn (China) or sg (Singapore). If this parameter is omitted or left empty, a null value is passed to the base service, which processes the request based on the site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn</para>
        /// </summary>
        [NameInMap("DataRegion")]
        [Validation(Required=false)]
        public string DataRegion { get; set; }

        /// <summary>
        /// <para>The Base64-encoded string of the image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Base64-encoded image string</para>
        /// </summary>
        [NameInMap("EncodedIcon")]
        [Validation(Required=false)]
        public string EncodedIcon { get; set; }

        /// <summary>
        /// <para>The ID of the industry to which the application belongs. Valid values:
        ///     - 0: Social networking
        ///     - 1: Photo and video
        ///     - 2: Productivity
        ///     - 3: Lifestyle
        ///     - 4: Food and drink
        ///     - 5: Utilities
        ///     - 6: Entertainment
        ///     - 7: Games
        ///     - 8: Kids
        ///     - 9: Education
        ///     - 10: News and magazines
        ///     - 11: Health and fitness
        ///     - 12: Travel
        ///     - 13: Music
        ///     - 14: Sports
        ///     - 15: Business
        ///     - 16: News
        ///     - 17: Finance
        ///     - 18: Reference
        ///     - 19: Navigation
        ///     - 20: Medical
        ///     - 21: Books
        ///     - 22: Weather
        ///     - 23: Smart IoT</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("IndustryId")]
        [Validation(Required=false)]
        public string IndustryId { get; set; }

        /// <summary>
        /// <para>The name of the application. The name can be up to 26 characters in length and cannot contain special characters other than underscores (_).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>My application</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The package name of the Android application. This parameter is required when you create an Android application.</para>
        /// 
        /// <b>Example:</b>
        /// <para>com.test.android</para>
        /// </summary>
        [NameInMap("PackageName")]
        [Validation(Required=false)]
        public string PackageName { get; set; }

        /// <summary>
        /// <para>The ID of the workspace to which the application belongs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("ProductId")]
        [Validation(Required=false)]
        public string ProductId { get; set; }

        /// <summary>
        /// <para>The type of the application. Valid values:
        ///     - 1: iOS
        ///     - 2: Android
        ///     - 8: Mobi web
        ///     - 9: Mobi mobile</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public int? Type { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mhub20170825.Models
{
    public class CreateAppResponseBody : TeaModel {
        /// <summary>
        /// <para>The basic information of the application.</para>
        /// </summary>
        [NameInMap("AppInfo")]
        [Validation(Required=false)]
        public CreateAppResponseBodyAppInfo AppInfo { get; set; }
        public class CreateAppResponseBodyAppInfo : TeaModel {
            /// <summary>
            /// <para>The AppKey of the application, which uniquely identifies the application in API requests.</para>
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
            /// <para>The UTC time when the application was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-12-16T06:25:52Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The data region of the application. A value of cn indicates China, and a value of sg indicates Singapore. The data region is fixed after the application is created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn</para>
            /// </summary>
            [NameInMap("DataRegion")]
            [Validation(Required=false)]
            public string DataRegion { get; set; }

            /// <summary>
            /// <para>The description of the application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Application description</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The UTC time when the application was last modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-12-16T06:25:52Z</para>
            /// </summary>
            [NameInMap("ModifyTime")]
            [Validation(Required=false)]
            public string ModifyTime { get; set; }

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

            /// <summary>
            /// <para>The ID of the workspace to which the application belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("ProductId")]
            [Validation(Required=false)]
            public int? ProductId { get; set; }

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

        /// <summary>
        /// <para>The unique identifier of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>126D4DDD-05A5-49B1-B18C-39C4A929****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class InsertMediaToSearchLibRequest : TeaModel {
        /// <summary>
        /// <para>The information about the image set. This parameter is supported only in IP camera scenarios. The MediaType parameter must be set to video.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;images&quot;: [
        ///         &quot;oss://[example-bucket-]/[object_path-]xxx1.jpg&quot;,
        ///         &quot;oss://[example-bucket-]/[object_path-]xxx2.jpg&quot;,
        ///         &quot;oss://[example-bucket-]/[object_path-]xxx3.jpg&quot;,
        ///         &quot;oss://[example-bucket-]/[object_path-]xxx4.jpg&quot;
        ///     ]
        /// }</para>
        /// </summary>
        [NameInMap("ImagesInput")]
        [Validation(Required=false)]
        public string ImagesInput { get; set; }

        /// <summary>
        /// <para>The URL of the video, audio, or image file to be added to the library. Do not use temporary URLs, and ensure that the source file is accessible.</para>
        /// <remarks>
        /// <para>Ensure that the file name is correct and the bucket is in the same region where the API is called. Otherwise, the file may not be found or the API call may fail.</para>
        /// <list type="bullet">
        /// <item><description>OSS URL (recommended): oss://[bucket name]/[file path], such as oss://[example-bucket-<b><b>]/[object_path-</b></b>].</description></item>
        /// <item><description>HTTP URL: a publicly downloadable URL, such as <a href="http://example-test-****.mp4">http://example-test-****.mp4</a>.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://[example-bucket-]/[object_path-]</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>The ID of the media asset. The ID must be unique. If you do not specify this parameter, the system automatically generates an ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>411bed50018971edb60b0764a0ec6***</para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>The type of the media asset. Default value: video. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>video: Video.</description></item>
        /// <item><description>image: Image.</description></item>
        /// <item><description>audio: Audio.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>video</para>
        /// </summary>
        [NameInMap("MediaType")]
        [Validation(Required=false)]
        public string MediaType { get; set; }

        /// <summary>
        /// <para>The information about the media asset. The value is a JSON string. Supported fields:</para>
        /// <list type="bullet">
        /// <item><description>title: the title, of the String type.</description></item>
        /// <item><description>customFields: the custom fields, of the JSONObject type. This parameter cannot be modified. Supported sub-fields include intField1 of the Integer type, and strField1 and strField2 of the String type.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;title&quot;:&quot;test&quot;,&quot;customFields&quot;:{&quot;intField1&quot;:12,&quot;strField1&quot;:&quot;abc&quot;}}</para>
        /// </summary>
        [NameInMap("MsgBody")]
        [Validation(Required=false)]
        public string MsgBody { get; set; }

        /// <summary>
        /// <para>The namespace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>name-1</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The name of the search library. You must call the CreateSearchLib operation to create the search library in advance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test1</para>
        /// </summary>
        [NameInMap("SearchLibName")]
        [Validation(Required=false)]
        public string SearchLibName { get; set; }

    }

}

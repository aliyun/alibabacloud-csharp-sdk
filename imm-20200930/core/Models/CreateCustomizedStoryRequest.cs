// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class CreateCustomizedStoryRequest : TeaModel {
        /// <summary>
        /// <para>The cover of the story. You can specify an image as the cover for the custom story.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Cover")]
        [Validation(Required=false)]
        public CreateCustomizedStoryRequestCover Cover { get; set; }
        public class CreateCustomizedStoryRequestCover : TeaModel {
            /// <summary>
            /// <para>The URI of the cover image for the story.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/test-object.jpg</para>
            /// </summary>
            [NameInMap("URI")]
            [Validation(Required=false)]
            public string URI { get; set; }

        }

        /// <summary>
        /// <para>The custom labels. These labels mark user-defined information for the story and can be used for retrieval.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;MyStoryLabel&quot;: &quot;HolidayStory&quot;
        /// }</para>
        /// </summary>
        [NameInMap("CustomLabels")]
        [Validation(Required=false)]
        public Dictionary<string, object> CustomLabels { get; set; }

        /// <summary>
        /// <para>The name of the dataset. For more information about how to obtain the name, see <a href="https://help.aliyun.com/document_detail/478160.html">Create a dataset</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dataset001</para>
        /// </summary>
        [NameInMap("DatasetName")]
        [Validation(Required=false)]
        public string DatasetName { get; set; }

        /// <summary>
        /// <para>The list of files for the custom story. Each custom story supports up to 100 files.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Files")]
        [Validation(Required=false)]
        public List<CreateCustomizedStoryRequestFiles> Files { get; set; }
        public class CreateCustomizedStoryRequestFiles : TeaModel {
            /// <summary>
            /// <para>The URI of a file in the story.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[
            ///       {
            ///             &quot;URI&quot;: &quot;oss://test-bucket/test-object_1.jpg&quot;
            ///       },
            /// {
            ///             &quot;URI&quot;: &quot;oss://test-bucket/test-object_2.jpg&quot;
            ///       }
            /// ]</para>
            /// </summary>
            [NameInMap("URI")]
            [Validation(Required=false)]
            public string URI { get; set; }

        }

        /// <summary>
        /// <para>The name of the project. For more information about how to obtain the name, see <a href="https://help.aliyun.com/document_detail/478153.html">Create a project</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>immtest</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The name of the story.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>name1</para>
        /// </summary>
        [NameInMap("StoryName")]
        [Validation(Required=false)]
        public string StoryName { get; set; }

        /// <summary>
        /// <para>The subtype of the story. Specifies the subtype of the album story to generate. For type descriptions and valid values, see <a href="https://help.aliyun.com/document_detail/2743998.html">Story types and subtypes</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Solo</para>
        /// </summary>
        [NameInMap("StorySubType")]
        [Validation(Required=false)]
        public string StorySubType { get; set; }

        /// <summary>
        /// <para>The type of the story. Specifies the type of the album story to generate. For type descriptions and valid values, see <a href="https://help.aliyun.com/document_detail/2743998.html">Story types and subtypes</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PeopleMemory</para>
        /// </summary>
        [NameInMap("StoryType")]
        [Validation(Required=false)]
        public string StoryType { get; set; }

    }

}

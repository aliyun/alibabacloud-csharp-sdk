// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetEditingProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The cloud editing project.</para>
        /// </summary>
        [NameInMap("Project")]
        [Validation(Required=false)]
        public GetEditingProjectResponseBodyProject Project { get; set; }
        public class GetEditingProjectResponseBodyProject : TeaModel {
            /// <summary>
            /// <para>The business configuration of the project. You can ignore this parameter for regular editing projects.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{ &quot;OutputMediaConfig&quot; : { &quot;StorageLocation&quot;: &quot;test-bucket.oss-cn-shanghai.aliyuncs.com&quot;, &quot;Path&quot;: &quot;test-path&quot; }, &quot;OutputMediaTarget&quot;: &quot;oss-object&quot;, &quot;ReservationTime&quot;: &quot;2021-06-21T08:05:00Z&quot; }</para>
            /// </summary>
            [NameInMap("BusinessConfig")]
            [Validation(Required=false)]
            public string BusinessConfig { get; set; }

            /// <summary>
            /// <para>The business status of the project. You can ignore this parameter for regular editing projects. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Reserving: The reservation is in progress.</description></item>
            /// <item><description>ReservationCanceled: The reservation is canceled.</description></item>
            /// <item><description>BroadCasting: The live streaming is in progress.</description></item>
            /// <item><description>LoadingFailed: Loading failed.</description></item>
            /// <item><description>LiveFinished: The live streaming is finished.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Reserving</para>
            /// </summary>
            [NameInMap("BusinessStatus")]
            [Validation(Required=false)]
            public string BusinessStatus { get; set; }

            /// <summary>
            /// <para>The media asset parameters corresponding to the template, in JSON format. If TemplateId is not empty, ClipsParam cannot be empty. For more information about the specific format, see <a href="https://help.aliyun.com/document_detail/445399.html">Create and use basic templates</a> and <a href="https://help.aliyun.com/document_detail/445389.html">Create and use advanced templates</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>See the template usage documentation</para>
            /// </summary>
            [NameInMap("ClipsParam")]
            [Validation(Required=false)]
            public string ClipsParam { get; set; }

            /// <summary>
            /// <para>The cover of the cloud editing project.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://aaa.bbb/your-cover.jpg">http://aaa.bbb/your-cover.jpg</a></para>
            /// </summary>
            [NameInMap("CoverURL")]
            [Validation(Required=false)]
            public string CoverURL { get; set; }

            /// <summary>
            /// <para>The method used to create the cloud editing project. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>OpenAPI</description></item>
            /// <item><description>AliyunConsole</description></item>
            /// <item><description>WebSDK</description></item>
            /// <item><description>LiveEditingOpenAPI</description></item>
            /// <item><description>LiveEditingConsole</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>OpenAPI</para>
            /// </summary>
            [NameInMap("CreateSource")]
            [Validation(Required=false)]
            public string CreateSource { get; set; }

            /// <summary>
            /// <para>The time when the cloud editing project was created. The time follows the ISO 8601 standard in UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-12-20T12:00:00Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the cloud editing project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample description</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The total duration of the cloud editing project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>24</para>
            /// </summary>
            [NameInMap("Duration")]
            [Validation(Required=false)]
            public long? Duration { get; set; }

            /// <summary>
            /// <para>The method used to edit the cloud editing project. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>OpenAPI</description></item>
            /// <item><description>AliyunConsole</description></item>
            /// <item><description>WebSDK</description></item>
            /// <item><description>LiveEditingOpenAPI</description></item>
            /// <item><description>LiveEditingConsole</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>OpenAPI</para>
            /// </summary>
            [NameInMap("ModifiedSource")]
            [Validation(Required=false)]
            public string ModifiedSource { get; set; }

            /// <summary>
            /// <para>The time when the cloud editing project was last modified. The time follows the ISO 8601 standard in UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-12-20T13:00:00Z</para>
            /// </summary>
            [NameInMap("ModifiedTime")]
            [Validation(Required=false)]
            public string ModifiedTime { get; set; }

            /// <summary>
            /// <para>The ID of the cloud editing project.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>fb2101bf24b2754cb318787dc</b></b></para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public string ProjectId { get; set; }

            /// <summary>
            /// <para>The type of the editing project. Default value: EditingProject. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>EditingProject: A regular editing project.</description></item>
            /// <item><description>LiveEditingProject: A live editing project.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>EditingProject</para>
            /// </summary>
            [NameInMap("ProjectType")]
            [Validation(Required=false)]
            public string ProjectType { get; set; }

            /// <summary>
            /// <para>The status of the cloud editing project. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Draft</description></item>
            /// <item><description>Editing</description></item>
            /// <item><description>Producing</description></item>
            /// <item><description>Produced</description></item>
            /// <item><description>ProduceFailed</description></item>
            /// <item><description>Deleted</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Editing</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The ID of the template.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>96e8864746a0b6f3</b></b></para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

            /// <summary>
            /// <para>The template type of the cloud editing project. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Timeline</description></item>
            /// <item><description>VETemplate</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Timeline</para>
            /// </summary>
            [NameInMap("TemplateType")]
            [Validation(Required=false)]
            public string TemplateType { get; set; }

            /// <summary>
            /// <para>The timeline of the cloud editing project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;VideoTracks&quot;:[{&quot;VideoTrackClips&quot;:[{&quot;MediaId&quot;:&quot;<b><b>9b4d7cf14dc7b83b0e801cbe</b></b>&quot;},{&quot;MediaId&quot;:&quot;<b><b>9b4d7cf14dc7b83b0e801cbe</b></b>&quot;},{&quot;MediaId&quot;:&quot;<b><b>1656bca4474999c961a6d2a2</b></b>&quot;}]}]}</para>
            /// </summary>
            [NameInMap("Timeline")]
            [Validation(Required=false)]
            public string Timeline { get; set; }

            /// <summary>
            /// <para>The error message for project conversion failure. This parameter is returned only when TimelineConvertStatus is ConvertFailed. It contains the detailed failure information of the project conversion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The StorageLocation must be in the same division(apiRegion) as ICE service access point.</para>
            /// </summary>
            [NameInMap("TimelineConvertErrorMessage")]
            [Validation(Required=false)]
            public string TimelineConvertErrorMessage { get; set; }

            /// <summary>
            /// <para>The timeline conversion status of the project. Converting an API-style timeline to a frontend-style timeline is an asynchronous process. This parameter takes effect only when RequestSource is set to WebSDK. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Unconverted: The timeline is not converted.</description></item>
            /// <item><description>Converting: The project is being converted.</description></item>
            /// <item><description>Converted: The project is converted.</description></item>
            /// <item><description>ConvertFailed: The project conversion failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Converted</para>
            /// </summary>
            [NameInMap("TimelineConvertStatus")]
            [Validation(Required=false)]
            public string TimelineConvertStatus { get; set; }

            /// <summary>
            /// <para>The title of the cloud editing project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample title</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>63E8B7C7-4812-46AD-0FA56029AC86</b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

using CahitEnes.Business.Abstract;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.EntityFramework;
using CahitEnes.DTO.Concrete;
using CahitEnes.DTO.Validators;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.Business.Concrete
{
    public class MessageService : ServiceBase<Message, MessageDto>
    {
        // Interface new'lenmez; onu uygulayan EfMessageDAL sınıfı new'lenir
        public MessageService() : this(new EfMessageDAL())
        {
        }

        public MessageService(IMessageDAL repository) : base(repository, new MessageValidator())
        {
        }

        protected override int GetId(MessageDto dto)
        {
            return dto.Id;
        }

        protected override MessageDto ToDto(Message entity)
        {
            return new MessageDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                Content = entity.Content,
                CreatedDate = entity.CreatedDate
            };
        }

        protected override void ToEntity(MessageDto dto, Message entity)
        {
            entity.Name = dto.Name;
            entity.Email = dto.Email;
            entity.Content = dto.Content;
            entity.CreatedDate = dto.CreatedDate;
        }
    }
}
